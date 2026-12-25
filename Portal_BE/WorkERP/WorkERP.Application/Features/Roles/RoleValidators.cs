using FluentValidation;

namespace WorkERP.Application.Features.Roles
{
    public class SetRolePermissionsRequestValidator : AbstractValidator<SetRolePermissionsRequest>
    {
        public SetRolePermissionsRequestValidator()
        {
            // An empty list is allowed: it removes all access from the role
            RuleFor(x => x.Permissions).NotNull();
        }
    }
}
