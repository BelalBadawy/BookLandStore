namespace BookLand.API.Extensions;

public static class ResponseResultExtensions
{
    public static IResult ToApiResult(
        this IResponseWrapper response,
        int? successCode = null,
        int? failureCode = null)
    {
        var statusCode = response.Code;

        if (statusCode <= 0)
        {
            statusCode = response.IsSuccessful
                ? successCode ?? StatusCodes.Status200OK
                : failureCode ?? StatusCodes.Status400BadRequest;
        }

        return Results.Json(response, statusCode: statusCode);
    }
}
