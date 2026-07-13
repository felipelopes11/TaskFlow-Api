using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Common;

namespace TaskFlow.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>
    /// Obtém o identificador do usuário autenticado a partir das claims do token JWT.
    /// </summary>
    protected Guid CurrentUserId
    {
        get
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var userId)
                ? userId
                : throw new InvalidOperationException("Não foi possível identificar o usuário autenticado.");
        }
    }

    protected ActionResult<T> FromResult<T>(Result<T> result)
    {
        if (result.Succeeded)
            return Ok(result.Value);

        return ToErrorResult<T>(result);
    }

    protected ActionResult ToErrorResult<T>(Result<T> result)
    {
        var problem = new ProblemDetails
        {
            Title = "Não foi possível concluir a operação.",
            Detail = result.Error,
            Status = result.ErrorType switch
            {
                ResultErrorType.NotFound => StatusCodes.Status404NotFound,
                ResultErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ResultErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ResultErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            }
        };

        return StatusCode(problem.Status!.Value, problem);
    }
}
