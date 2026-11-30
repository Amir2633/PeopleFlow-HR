using PeopleFlow.Domain.Common;

namespace PeopleFlow.Domain.Shared;

public class OutboxMessage : TenantOwnedEntity
{
    public string Type { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; private set; }
    public string? Error { get; private set; }
    public int AttemptCount { get; private set; }

    private OutboxMessage() { }

    public OutboxMessage(Guid companyId, string type, string payload) : base(companyId)
    {
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type is required.", nameof(type));
        Type = type.Trim();
        Payload = payload ?? string.Empty;
    }

    public void MarkProcessed() => ProcessedAtUtc = DateTime.UtcNow;
    public void MarkFailed(string error) { Error = error; AttemptCount++; }
}