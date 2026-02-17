using MediatR;
using Microsoft.Extensions.Logging;

namespace CorpTemplate.Application.Common.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var startedAt = DateTimeOffset.UtcNow;

        _logger.LogInformation("Handling {RequestName}", requestName);

        var response = await next();

        var elapsedMs = (DateTimeOffset.UtcNow - startedAt).TotalMilliseconds;
        _logger.LogInformation("Handled {RequestName} in {ElapsedMs:0.00} ms", requestName, elapsedMs);

        return response;
    }
}
