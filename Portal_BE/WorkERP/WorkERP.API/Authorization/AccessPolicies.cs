using Microsoft.AspNetCore.Authorization;
using WorkERP.Shared.Constants;

namespace WorkERP.API.Authorization
{
    public static class AccessPolicies
    {
        public static void AddAccessPolicies(this AuthorizationOptions options)
        {
            var loggedInWithOwnPassword = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireAssertion(context => !context.User.HasClaim(c => c.Type == ClaimNames.MustChangePassword))
                .Build();

            options.DefaultPolicy = loggedInWithOwnPassword;     // used by a plain [Authorize]
            options.FallbackPolicy = loggedInWithOwnPassword;    // used when there is no [Authorize] at all

            options.AddPolicy(PolicyNames.AllowTemporaryPassword, policy => policy.RequireAuthenticatedUser());
        }
    }
}
