using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Authorization
{
    public static class PermissionPolicies
    {
        // One policy for every permission, with the same name.
        // Use it as: [Authorize(Policy = PermissionNames.UsersCreate)]
        public static void AddPermissionPolicies(this AuthorizationOptions options)
        {
            var permissions = typeof(PermissionNames)
                .GetFields(BindingFlags.Public | BindingFlags.Static)
                .Select(field => (string)field.GetRawConstantValue()!);

            foreach (var permission in permissions)
            {
                options.AddPolicy(permission, policy => policy.RequireAssertion(context =>
                    context.User.IsInRole(RoleNames.Admin) ||
                    context.User.HasClaim(ClaimNames.Permission, permission)));
            }
        }
    }
}
