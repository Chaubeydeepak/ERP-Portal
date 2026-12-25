using System.IdentityModel.Tokens.Jwt;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using WorkERP.Application.Common;
using WorkERP.Shared.Constants;
using WorkERP.Shared.Results;

namespace WorkERP.API.Controllers
{
    // Code that several controllers share
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected Actor CurrentActor => new(
            Guid.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value),
            User.IsInRole(RoleNames.Admin),
            User.FindAll(ClaimNames.Permission).Select(c => c.Value).ToHashSet());

        // Returns a 400 response if the input is wrong, otherwise null
        protected async Task<ActionResult?> ValidateAsync<T>(T request, CancellationToken cancellationToken)
        {
            var validator = HttpContext.RequestServices.GetRequiredService<IValidator<T>>();
            var validation = await validator.ValidateAsync(request, cancellationToken);

            return validation.IsValid
                ? null
                : BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        }

        protected ActionResult ToProblem(Error error) => Problem(
            title: error.Message,
            statusCode: error.Type switch
            {
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            });
    }
}
