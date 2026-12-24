using Dotrails.BuildingBlocks.Domain;
using Microsoft.AspNetCore.Http;

namespace Dotrails.BuildingBlocks.Infrastructure.Web;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result) =>
        result.IsSuccess ? Results.NoContent() : MapError(result.Error);

    public static IResult ToHttpResult<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : MapError(result.Error);

    public static IResult ToCreatedHttpResult<T>(this Result<T> result, Func<T, string> uriFactory) =>
        result.IsSuccess ? Results.Created(uriFactory(result.Value), result.Value) : MapError(result.Error);

    private static IResult MapError(Error error) =>
        Results.Problem(
            title: error.Code,
            detail: error.Description,
            statusCode: error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            });
}
