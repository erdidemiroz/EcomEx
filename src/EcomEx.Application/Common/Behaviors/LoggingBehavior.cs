using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EcomEx.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse>(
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
        var uniqueId = Guid.NewGuid().ToString();
        var timer = Stopwatch.StartNew();

        logger.LogInformation(
            "Begin Request Id:{UniqueId}, RequestName:{RequestName}, Request:{@Request}",
            uniqueId, requestName, request);

        try
        {
            var response = await next(cancellationToken);

            timer.Stop();
            var elapsedMilliseconds = timer.ElapsedMilliseconds;

            if (elapsedMilliseconds > 500)
            {
                logger.LogWarning(
                    "Long Running Request Id:{UniqueId}, RequestName:{RequestName} ({ElapsedMilliseconds} milliseconds), Request:{@Request}",
                    uniqueId, requestName, elapsedMilliseconds, request);
            }
            else
            {
                logger.LogInformation(
                    "End Request Id:{UniqueId}, RequestName:{RequestName} ({ElapsedMilliseconds} milliseconds)",
                    uniqueId, requestName, elapsedMilliseconds);
            }

            return response;
        }
        catch (Exception ex)
        {
            timer.Stop();
            logger.LogError(
                ex,
                "Request Failure Id:{UniqueId}, RequestName:{RequestName}, Error:{Error} ({ElapsedMilliseconds} milliseconds)",
                uniqueId, requestName, ex.Message, timer.ElapsedMilliseconds);

            throw;
        }
    }
}
