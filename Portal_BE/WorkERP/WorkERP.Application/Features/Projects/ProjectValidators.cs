using FluentValidation;

namespace WorkERP.Application.Features.Projects
{
    public class SaveProjectRequestValidator : AbstractValidator<SaveProjectRequest>
    {
        public SaveProjectRequestValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).MaximumLength(1000);
        }
    }
}
