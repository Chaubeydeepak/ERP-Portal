using Microsoft.EntityFrameworkCore;
using WorkERP.Application.Common;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.Application.Features.Projects
{
    public class ProjectService : IProjectService
    {
        private static readonly Error ProjectNotFound = new(ErrorType.NotFound, "Project not found.");
        private static readonly Error NameUsed = new(ErrorType.Conflict, "A project with this name already exists.");

        private readonly IApplicationDbContext _db;
        private readonly ICurrentUser _currentUser;

        public ProjectService(IApplicationDbContext db, ICurrentUser currentUser)
        {
            _db = db;
            _currentUser = currentUser;
        }

        public Task<PagedResult<ProjectResponse>> GetAllAsync(PageQuery page, Actor actor, CancellationToken cancellationToken) =>
            Project(_db.VisibleProjects(actor).OrderBy(p => p.Number)).ToPagedAsync(page, cancellationToken);

        public async Task<Result<ProjectResponse>> GetByNumberAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var project = await Project(_db.VisibleProjects(actor).Where(p => p.Number == number)).FirstOrDefaultAsync(cancellationToken);
            return project is null ? ProjectNotFound : Result<ProjectResponse>.Success(project);
        }

        public async Task<Result<ProjectResponse>> CreateAsync(SaveProjectRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var project = new Project();
            _db.Projects.Add(project);

            // whoever creates a project works on it; an Admin sees everything without being a member
            if (!actor.IsAdmin) _db.ProjectMembers.Add(new ProjectMember { ProjectId = project.Id, UserId = actor.Id });

            return await SaveAsync(project, request, actor, cancellationToken);
        }

        public async Task<Result<ProjectResponse>> UpdateAsync(int number, SaveProjectRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, actor, cancellationToken);
            return project is null ? ProjectNotFound : await SaveAsync(project, request, actor, cancellationToken);
        }

        public async Task<Result> DeleteAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, actor, cancellationToken);
            if (project is null) return Result.Failure(ProjectNotFound.Type, ProjectNotFound.Message);
            if (!actor.IsAdmin) return Result.Failure(ErrorType.Forbidden, "Only an Admin can delete a project.");

            if (await _db.Tasks.AnyAsync(t => t.ProjectId == project.Id, cancellationToken))
            {
                return Result.Failure(ErrorType.Conflict, "This project still has tasks. Move or delete them first.");
            }

            project.IsDeleted = true;
            await _db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        private IQueryable<ProjectResponse> Project(IQueryable<Project> projects)
        {
            var showWho = _currentUser.Can(PermissionNames.AuditView);

            return projects.Select(p => new ProjectResponse(
                p.Number, p.Name, p.Description, p.CreatedAt, p.UpdatedAt,
                showWho ? _db.Users.Where(u => u.Id == p.CreatedById).Select(u => u.FullName).FirstOrDefault() : null,
                showWho ? _db.Users.Where(u => u.Id == p.UpdatedById).Select(u => u.FullName).FirstOrDefault() : null));
        }

        public async Task<Result<List<ProjectMemberResponse>>> GetMembersAsync(int number, Actor actor, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, actor, cancellationToken);
            if (project is null) return ProjectNotFound;

            return Result<List<ProjectMemberResponse>>.Success(await MembersOf(project.Id, cancellationToken));
        }

        // The request holds the full list of members
        public async Task<Result<List<ProjectMemberResponse>>> SetMembersAsync(int number, SetProjectMembersRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, actor, cancellationToken);
            if (project is null) return ProjectNotFound;

            var wantedNumbers = request.UserNumbers.Distinct().ToList();
            var wanted = await _db.Users
                .Where(u => wantedNumbers.Contains(u.Number) && u.IsActive)
                .Select(u => new MemberUser(u.Id, u.UserRoles.All(ur => ur.Role.Name == RoleNames.Employee)))
                .ToListAsync(cancellationToken);

            var links = await _db.ProjectMembers
                .Where(m => m.ProjectId == project.Id)
                .Select(m => new { Link = m, IsEmployee = m.User.UserRoles.All(ur => ur.Role.Name == RoleNames.Employee), m.User.IsActive })
                .ToListAsync(cancellationToken);

            var current = links.Select(l => l.Link.UserId).ToHashSet();
            var wantedIds = wanted.Select(u => u.Id).ToHashSet();

            // Others than an Admin add and remove only Employees; the other members stay
            if (!actor.IsAdmin && wanted.Any(u => !u.IsEmployee && !current.Contains(u.Id)))
            {
                return new Error(ErrorType.Forbidden, "You can add only employees to a project.");
            }

            // inactive members are not in the list the screen offers, so they are left as they are
            _db.ProjectMembers.RemoveRange(links
                .Where(l => !wantedIds.Contains(l.Link.UserId) && l.IsActive && (actor.IsAdmin || l.IsEmployee))
                .Select(l => l.Link));

            foreach (var userId in wantedIds.Where(id => !current.Contains(id)))
            {
                _db.ProjectMembers.Add(new ProjectMember { ProjectId = project.Id, UserId = userId });
            }

            await _db.SaveChangesAsync(cancellationToken);
            return Result<List<ProjectMemberResponse>>.Success(await MembersOf(project.Id, cancellationToken));
        }

        private Task<List<ProjectMemberResponse>> MembersOf(Guid projectId, CancellationToken cancellationToken) =>
            _db.ProjectMembers
                .Where(m => m.ProjectId == projectId)
                .OrderBy(m => m.User.FullName)
                .Select(m => new ProjectMemberResponse(
                    m.User.Number, m.User.FullName, m.User.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault() ?? ""))
                .ToListAsync(cancellationToken);

        private record MemberUser(Guid Id, bool IsEmployee);

        private Task<Project?> FindAsync(int number, Actor actor, CancellationToken cancellationToken) =>
            _db.VisibleProjects(actor).FirstOrDefaultAsync(p => p.Number == number, cancellationToken);

        private async Task<Result<ProjectResponse>> SaveAsync(Project project, SaveProjectRequest request, Actor actor, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim();

            if (await _db.Projects.AnyAsync(p => p.Name == name && p.Id != project.Id, cancellationToken))
            {
                return NameUsed;
            }

            project.Name = name;
            project.Description = request.Description?.Trim();

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return NameUsed;    // two requests with the same name at the same moment
            }

            return await GetByNumberAsync(project.Number, actor, cancellationToken);
        }

    }
}
