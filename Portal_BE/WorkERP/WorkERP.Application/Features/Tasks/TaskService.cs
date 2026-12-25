using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Common;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Domain.Enums;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Helpers;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Tasks
{
    public class TaskService : ITaskService
    {
        private static readonly Error TaskNotFound = new(ErrorType.NotFound, "Task not found.");
        private static readonly Error CannotAssign = new(ErrorType.Forbidden, "You are not allowed to assign tasks to others.");
        private static readonly Error UnknownProject = new(ErrorType.Validation, "Project does not exist.");
        private static readonly Error UnknownAssignee = new(ErrorType.Validation, "Assignee does not exist or is not active.");

        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;
        private readonly AppClock _clock;

        public TaskService(IApplicationDbContext db, ICurrentUser currentUser, AppClock clock)
        {
            _db = db;
            _currentUser = currentUser;
            _clock = clock;
        }

        public Task<PagedResult<TaskResponse>> GetAllAsync(TaskFilter filter, PageQuery page, Actor actor, CancellationToken cancellationToken) =>
            // VisibleTo comes first, so a filter can never show a hidden task
            Project(VisibleTo(actor).Filter(filter).Sort(filter.SortBy, filter.Desc)).ToPagedAsync(page, cancellationToken);

        public Task<PagedResult<TaskResponse>> GetMineAsync(MyTaskView view, PageQuery page, Actor actor, CancellationToken cancellationToken) =>
            Project(MyOpenTasks(actor).InView(view, _clock.Today).Sort(TaskSort.DueDate, desc: false))
                .ToPagedAsync(page, cancellationToken);

        public async Task<MyTaskSummary> GetMySummaryAsync(Actor actor, CancellationToken cancellationToken)
        {
            var mine = MyOpenTasks(actor);
            var today = _clock.Today;

            return new MyTaskSummary(
                await mine.CountAsync(cancellationToken),
                await mine.InView(MyTaskView.Today, today).CountAsync(cancellationToken),
                await mine.InView(MyTaskView.Overdue, today).CountAsync(cancellationToken),
                await mine.InView(MyTaskView.Upcoming, today).CountAsync(cancellationToken),
                await mine.InView(MyTaskView.NoDate, today).CountAsync(cancellationToken));
        }

        private IQueryable<TaskItem> MyOpenTasks(Actor actor) =>
            _db.Tasks.Where(t => t.AssigneeId == actor.Id).Open();

        public async Task<Result<TaskResponse>> GetByNumberAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var task = await Project(VisibleTo(actor).Where(t => t.Number == number)).FirstOrDefaultAsync(cancellationToken);
            return task is null ? TaskNotFound : Result<TaskResponse>.Success(task);
        }

        public async Task<Result<TaskResponse>> CreateAsync(CreateTaskRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var assignee = await FindUserAsync(request.AssigneeNumber, cancellationToken);
            if (request.AssigneeNumber is not null && assignee is null) return UnknownAssignee;

            var assigneeId = assignee?.Id;

            // Without the permission to assign, a new task is always your own
            if (!actor.Can(PermissionNames.TasksAssign))
            {
                if (assigneeId is not null && assigneeId != actor.Id) return CannotAssign;
                assigneeId = actor.Id;
            }

            if (assignee is { IsActive: false }) return UnknownAssignee;

            var projectId = await FindProjectIdAsync(request.ProjectNumber, cancellationToken);
            if (request.ProjectNumber is not null && projectId is null) return UnknownProject;

            var task = new TaskItem
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Priority = request.Priority,
                Type = request.Type,
                DueDate = request.DueDate,
                ProjectId = projectId,
                AssigneeId = assigneeId,
                CreatedById = actor.Id
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync(cancellationToken);    // the database fills task.Number

            return await GetByNumberAsync(task.Number, actor, cancellationToken);
        }

        public async Task<Result<TaskResponse>> UpdateAsync(int number, UpdateTaskRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var task = await VisibleTo(actor).FirstOrDefaultAsync(t => t.Number == number, cancellationToken);
            if (task is null) return TaskNotFound;

            var canAssign = actor.Can(PermissionNames.TasksAssign);
            var assignee = await FindUserAsync(request.AssigneeNumber, cancellationToken);
            if (request.AssigneeNumber is not null && assignee is null) return UnknownAssignee;

            // For someone who cannot assign, an empty assignee means "leave it as it is"
            var assigneeId = canAssign ? assignee?.Id : assignee?.Id ?? task.AssigneeId;

            if (assigneeId != task.AssigneeId)
            {
                if (!canAssign) return CannotAssign;
                if (assignee is { IsActive: false }) return UnknownAssignee;
            }

            var projectId = await FindProjectIdAsync(request.ProjectNumber, cancellationToken);
            if (request.ProjectNumber is not null && projectId is null) return UnknownProject;

            if (request.Status != task.Status)
            {
                task.CompletedAt = request.Status == WorkTaskStatus.Done ? DateTime.UtcNow : null;
            }

            task.Title = request.Title.Trim();
            task.Description = request.Description?.Trim();
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.Type = request.Type;
            task.DueDate = request.DueDate;
            task.ProjectId = projectId;
            task.AssigneeId = assigneeId;

            await _db.SaveChangesAsync(cancellationToken);

            // The person may no longer see the task after giving it away, so read it without that check
            var saved = await Project(_db.Tasks.Where(t => t.Id == task.Id)).FirstAsync(cancellationToken);
            return Result<TaskResponse>.Success(saved);
        }

        public async Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var task = await VisibleTo(actor).FirstOrDefaultAsync(t => t.Number == number, cancellationToken);
            if (task is null) return Result.Failure(TaskNotFound.Type, TaskNotFound.Message);

            task.IsDeleted = true;
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        // The one place that decides which tasks a user may see or change
        private IQueryable<TaskItem> VisibleTo(Actor actor) =>
            actor.Can(PermissionNames.TasksViewAll)
                ? _db.Tasks
                : _db.Tasks.Where(t => t.CreatedById == actor.Id || t.AssigneeId == actor.Id);

        // One SQL query that reads only the columns in the response
        private IQueryable<TaskResponse> Project(IQueryable<TaskItem> tasks)
        {
            var showWho = _currentUser.Can(PermissionNames.AuditView);

            return
            tasks.Select(t => new TaskResponse(
                t.Number, "WERP-" + t.Number, t.Title, t.Description, t.Status, t.Priority, t.Type, t.DueDate, t.CompletedAt,
                (int?)t.Project!.Number, t.Project!.Name,
                (int?)t.CreatedBy!.Number, t.CreatedBy!.FullName,
                (int?)t.Assignee!.Number, t.Assignee!.FullName,
                t.CreatedAt, t.UpdatedAt,
                showWho ? _db.Users.Where(u => u.Id == t.UpdatedById).Select(u => u.FullName).FirstOrDefault() : null));
        }

        private Task<Guid?> FindProjectIdAsync(int? number, CancellationToken cancellationToken) =>
            number is null
                ? Task.FromResult<Guid?>(null)
                : _db.Projects.Where(p => p.Number == number).Select(p => (Guid?)p.Id).FirstOrDefaultAsync(cancellationToken);

        private async Task<FoundUser?> FindUserAsync(int? number, CancellationToken cancellationToken) =>
            number is null
                ? null
                : await _db.Users.Where(u => u.Number == number).Select(u => new FoundUser(u.Id, u.IsActive)).FirstOrDefaultAsync(cancellationToken);

        private record FoundUser(Guid Id, bool IsActive);
    }
}
