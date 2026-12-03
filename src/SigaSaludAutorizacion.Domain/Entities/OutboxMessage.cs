using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;

/// <summary>
/// Represents an integration event persisted atomically inside the same database transaction
/// (Transactional Outbox Pattern) for reliable asynchronous publishing.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; private set; }
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; }
    public DateTime? ProcessedAtUtc { get; private set; }
    public string? Error { get; private set; }
    public int RetryCount { get; private set; }

    private OutboxMessage() { }

    private OutboxMessage(string eventType, string payload)
    {
        if (string.IsNullOrWhiteSpace(eventType))
            throw new DomainException("EventType no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(payload))
            throw new DomainException("Payload no puede estar vacío.");

        Id = Guid.NewGuid();
        EventType = eventType.Trim();
        Payload = payload;
        OccurredAtUtc = DateTime.UtcNow;
    }

    public static OutboxMessage Create(string eventType, string payload)
    {
        return new OutboxMessage(eventType, payload);
    }

    public void MarkProcessed(DateTime processedAtUtc)
    {
        ProcessedAtUtc = processedAtUtc;
        Error = null;
    }

    public void MarkFailed(string error)
    {
        RetryCount++;
        Error = error.Length > 1000 ? error[..1000] : error;
    }
}
