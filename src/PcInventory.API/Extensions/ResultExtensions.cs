using Microsoft.AspNetCore.Mvc;
using PcInventory.Application.Common;

namespace PcInventory.API.Extensions;

public static class ResultExtensions
{
    public static ActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess)
            return new OkResult();

        return ToErrorActionResult(result.Error, result.ErrorType);
    }

    public static ActionResult<T> ToActionResult<T>(this Result<T> result)
    {
        if (result.IsSuccess)
            return new OkObjectResult(result.Value);

        return ToErrorActionResult(result.Error, result.ErrorType);
    }

    public static ActionResult<T> ToActionResult<T>(this Result<T> result, Func<T, ActionResult<T>> onSuccess)
    {
        if (result.IsSuccess)
            return onSuccess(result.Value!);

        return ToErrorActionResult(result.Error, result.ErrorType);
    }

    public static ActionResult ToCreatedResult<T>(this Result<T> result, string actionName, Func<T, object> routeValues)
    {
        if (result.IsSuccess)
            return new CreatedAtActionResult(actionName, null, routeValues(result.Value!), result.Value);

        return ToErrorActionResult(result.Error, result.ErrorType);
    }

    public static ActionResult ToNoContentResult(this Result result)
    {
        if (result.IsSuccess)
            return new NoContentResult();

        return ToErrorActionResult(result.Error, result.ErrorType);
    }

    private static ActionResult ToErrorActionResult(string? error, ErrorType errorType)
    {
        return errorType switch
        {
            ErrorType.NotFound => new NotFoundObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not Found",
                Detail = error
            }),
            ErrorType.Validation => new BadRequestObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = error
            }),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Unauthorized",
                Detail = error
            }),
            ErrorType.Forbidden => new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Forbidden",
                Detail = error
            })
            { StatusCode = StatusCodes.Status403Forbidden },
            ErrorType.Conflict => new ConflictObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = error
            }),
            _ => new ObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error",
                Detail = error
            })
            { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }
}
