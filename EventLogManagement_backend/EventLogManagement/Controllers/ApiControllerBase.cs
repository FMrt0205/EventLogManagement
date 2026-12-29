using EventLogManagement.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventLogManagement.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected int CurrentUserId => Int32.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        protected bool IsAdmin => User.IsInRole("Admin");

        protected ActionResult ToActionResult(ServiceResult result) => result.Type switch
        {
            ServiceResultType.Success => NoContent(),
            ServiceResultType.NotFound => result.Message is null ? NotFound() : NotFound(result.Message),
            ServiceResultType.Forbidden => Forbid(),
            ServiceResultType.BadRequest => BadRequest(result.Message),
            _ => StatusCode(500)
        };

        protected ActionResult ToActionResult<T>(ServiceResult<T> result)
        {
            return result.IsSuccess ? Ok(result.Data) : ToActionResult((ServiceResult)result);
        }
    }
}
