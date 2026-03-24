// API/Common/BaseController.cs
using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Controllers;

[ApiController]
public class BaseController : ControllerBase
{
    protected IActionResult ToResponse<T>(Result<T> result)
    {
        if (result.Success)
            return Ok(result);

        return result.ErrorCode switch
        {
            "NOT_FOUND" => NotFound(result),
            "ALREADY_CLOCKED_IN" => Conflict(result),
            "NOT_CLOCKED_IN" => UnprocessableEntity(result),
            "UNAUTHORIZED" => Unauthorized(result),
            "FORBIDDEN" => Forbid(),
            _ => BadRequest(result)
        };
    }
}