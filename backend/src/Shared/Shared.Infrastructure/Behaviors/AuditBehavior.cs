using MediatR;
using Microsoft.Extensions.Logging;

namespace Shared.Infrastructure.Behaviors;

public class AuditBehavior<TRequest, TResponse>(ILogger<AuditBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var requestName = typeof(TRequest).Name;
        logger.LogInformation("[AUDIT] Request {RequestName} started at {Time}", requestName, DateTime.UtcNow);

        var response = await next();

        logger.LogInformation("[AUDIT] Request {RequestName} completed at {Time}", requestName, DateTime.UtcNow);
        return response;
    }
}
