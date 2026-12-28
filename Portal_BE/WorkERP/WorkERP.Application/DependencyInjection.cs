using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WorkERP.Application.Features.AuditLogs;
using WorkERP.Application.Features.Auth;
using WorkERP.Application.Features.Projects;
using WorkERP.Application.Features.Tasks;
using WorkERP.Application.Features.Roles;
using WorkERP.Application.Features.Users;

namespace WorkERP.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddSingleton<UnknownLoginTracker>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<IAuditLogService, AuditLogService>();

            return services;
        }
    }
}
