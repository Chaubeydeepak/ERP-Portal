using FluentValidation;

namespace WorkERP.Application.Features.Users
{
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(x => x.PhoneNumber).MaximumLength(20);
            RuleFor(x => x.TemporaryPassword).NotEmpty().MinimumLength(8).MaximumLength(72);
            RuleFor(x => x.Roles).Must(roles => roles is { Count: 1 }).WithMessage("Choose exactly one role.");
        }
    }

    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.PhoneNumber).MaximumLength(20);
        }
    }

    public class SetUserRolesRequestValidator : AbstractValidator<SetUserRolesRequest>
    {
        public SetUserRolesRequestValidator()
        {
            RuleFor(x => x.Roles).Must(roles => roles is { Count: 1 }).WithMessage("Choose exactly one role.");
        }
    }

    public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
    {
        public ResetPasswordRequestValidator()
        {
            RuleFor(x => x.TemporaryPassword).NotEmpty().MinimumLength(8).MaximumLength(72);
        }
    }
}
