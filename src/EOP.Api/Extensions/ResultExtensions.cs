using EOP.SharedKernel.Results;

using Microsoft.AspNetCore.Mvc;



namespace EOP.Api.Extensions;



public static class ResultExtensions

{

    public static IActionResult ToActionResult(this Result result)

    {

        if (result.IsSuccess)

        {

            return new NoContentResult();

        }



        return ToFailureResult(result.Error);

    }



    public static IActionResult ToActionResult<T>(this Result<T> result)

    {

        if (result.IsSuccess)

        {

            return new OkObjectResult(result.Value);

        }



        return ToFailureResult(result.Error);

    }



    public static IActionResult ToCreatedResult<T>(this Result<T> result, string routeName, object routeValues)

    {

        if (result.IsSuccess)

        {

            return new CreatedAtRouteResult(routeName, routeValues, result.Value);

        }



        return ToFailureResult(result.Error);

    }



    private static IActionResult ToFailureResult(Error error)

    {

        var statusCode = MapStatusCode(error.Code);

        var problemDetails = new ProblemDetails

        {

            Status = statusCode,

            Title = MapTitle(statusCode),

            Detail = error.Message,

            Type = $"https://eop.local/errors/{error.Code}"

        };



        problemDetails.Extensions["code"] = error.Code;



        return new ObjectResult(problemDetails)

        {

            StatusCode = statusCode,

            ContentTypes = { "application/problem+json" }

        };

    }



    private static int MapStatusCode(string errorCode)

    {

        if (errorCode.Contains("NotFound", StringComparison.Ordinal))

        {

            return StatusCodes.Status404NotFound;

        }



        if (errorCode.Contains("Forbidden", StringComparison.Ordinal) ||

            errorCode.Contains("AccessDenied", StringComparison.Ordinal))

        {

            return StatusCodes.Status403Forbidden;

        }



        if (errorCode.Contains("Unauthorized", StringComparison.Ordinal) ||

            errorCode.Contains("InvalidCredentials", StringComparison.Ordinal) ||

            errorCode.Contains("InvalidRefreshToken", StringComparison.Ordinal))

        {

            return StatusCodes.Status401Unauthorized;

        }



        if (errorCode.Contains("Conflict", StringComparison.Ordinal))

        {

            return StatusCodes.Status409Conflict;

        }



        return StatusCodes.Status400BadRequest;

    }



    private static string MapTitle(int statusCode) => statusCode switch

    {

        StatusCodes.Status404NotFound => "Resource not found.",

        StatusCodes.Status403Forbidden => "Access denied.",

        StatusCodes.Status401Unauthorized => "Unauthorized.",

        StatusCodes.Status409Conflict => "Conflict.",

        _ => "Request failed."

    };

}


