using System.Diagnostics;
using Dotrails.BuildingBlocks.Domain;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Dotrails.BuildingBlocks.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var sw = Stopwatch.StartNew();

        logger.LogInformation("Handling {RequestName}", requestName);

        var response = await next(cancellationToken);
        sw.Stop();

        if (response is Result { IsFailure: true } result)
        {
            logger.LogWarning(
                "Request {RequestName} completed with domain error {ErrorCode} in {ElapsedMs} ms",
                requestName,
                result.Error.Code,
                sw.ElapsedMilliseconds);
        }
        else
        {
            logger.LogInformation(
                "Handled {RequestName} in {ElapsedMs} ms",
                requestName,
                sw.ElapsedMilliseconds);
        }

        return response;
    }
}
