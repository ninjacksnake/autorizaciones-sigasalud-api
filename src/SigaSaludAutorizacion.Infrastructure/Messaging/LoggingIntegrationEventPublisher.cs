using Microsoft.Extensions.Logging;
using SigaSaludAutorizacion.Application.Abstractions.Messaging;

namespace SigaSaludAutorizacion.Infrastructure.Messaging;

/// <summary>
/// Default integration event publisher that emits structured logs.
/// Can be replaced by a RabbitMQ or Azure Service Bus publisher via DI without changing domain or application logic.
/// </summary>
public sealed class LoggingIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly ILogger<LoggingIntegrationEventPublisher> _logger;

    public LoggingIntegrationEventPublisher(ILogger<LoggingIntegrationEventPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(
        string eventType,
        string payload,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Published integration event {EventType} with payload {Payload}",
            eventType,
            payload);

        return Task.CompletedTask;
    }
}
