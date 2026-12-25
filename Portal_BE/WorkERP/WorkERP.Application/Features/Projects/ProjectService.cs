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

        public Task<PagedResult<ProjectResponse>> GetAllAsync(PageQuery page, CancellationToken cancellationToken) =>
            Project(_db.Projects.OrderBy(p => p.Number)).ToPagedAsync(page, cancellationToken);

        public async Task<Result<ProjectResponse>> GetByNumberAsync(int number, CancellationToken cancellationToken)
        {
            var project = await Project(_db.Projects.Where(p => p.Number == number)).FirstOrDefaultAsync(cancellationToken);
            return project is null ? ProjectNotFound : Result<ProjectResponse>.Success(project);
        }

        public async Task<Result<ProjectResponse>> CreateAsync(SaveProjectRequest request, CancellationToken cancellationToken)
        {
            var project = new Project();
            _db.Projects.Add(project);
            return await SaveAsync(project, request, cancellationToken);
        }

        public async Task<Result<ProjectResponse>> UpdateAsync(int number, SaveProjectRequest request, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, cancellationToken);
            return project is null ? ProjectNotFound : await SaveAsync(project, request, cancellationToken);
        }

        public async Task<Result> DeleteAsync(int number, CancellationToken cancellationToken)
        {
            var project = await FindAsync(number, cancellationToken);
            if (project is null) return Result.Failure(ProjectNotFound.Type, ProjectNotFound.Message);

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

        private Task<Project?> FindAsync(int number, CancellationToken cancellationToken) =>
            _db.Projects.FirstOrDefaultAsync(p => p.Number == number, cancellationToken);

        private async Task<Result<ProjectResponse>> SaveAsync(Project project, SaveProjectRequest request, CancellationToken cancellationToken)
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

            return await GetByNumberAsync(project.Number, cancellationToken);
        }

    }
}
