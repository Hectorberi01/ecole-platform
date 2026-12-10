using System.Diagnostics;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Application.Behaviors;

internal sealed partial class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(next);
        var name = typeof(TRequest).Name;
        var start = Stopwatch.GetTimestamp();
        var response = await next();
        var elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        if (response is IResultBase { IsSuccess: false } failed)
        {
            LogFailure(logger, name, failed.Error.Code, elapsed);
        }
        else
        {
            LogSuccess(logger, name, elapsed);
        }

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Request} traitée en {ElapsedMs} ms")]
    private static partial void LogSuccess(ILogger logger, string request, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Request} en échec ({ErrorCode}) en {ElapsedMs} ms")]
    private static partial void LogFailure(ILogger logger, string request, string errorCode, double elapsedMs);
}
