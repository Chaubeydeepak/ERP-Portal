using WorkERP.Application.Common;
using WorkERP.Application.Interfaces;
using WorkERP.Domain.Entities;

namespace WorkERP.Application.Features.Projects
{
    public static class ProjectAccess
    {
        // The one place that decides which projects a user may see: an Admin all, others where they are a member
        public static IQueryable<Project> VisibleProjects(this IApplicationDbContext db, Actor actor) =>
            actor.IsAdmin
                ? db.Projects
                : db.Projects.Where(p => p.Members.Any(m => m.UserId == actor.Id));
    }
}
