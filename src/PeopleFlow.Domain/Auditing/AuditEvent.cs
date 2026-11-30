using PeopleFlow.Domain.Common;

namespace PeopleFlow.Domain.Auditing;

public enum AuditOutcome { Succeeded, Rejected, Failed }
public enum SensitivityLevel { Normal, Sensitive, Restricted }

public class AuditEvent : TenantOwnedEntity
{
    public Guid ActorUserId { get; private set; }
    public string ActorRoleSnapshot { get; private set; } = string.Empty;
    public string ActionType { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public Guid EntityId { get; private set; }
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;
    public string? Reason { get; private set; }
    public AuditOutcome Outcome { get; private set; } = AuditOutcome.Succeeded;
    public string? CorrelationId { get; private set; }
    public string? SourceReference { get; private set; }
    public string? PreviousHash { get; private set; }
    public string? EventHash { get; private set; }
    public string ArchiveStatus { get; private set; } = "Pending";

    public ICollection<AuditEventDetail> Details { get; private set; } = new List<AuditEventDetail>();

    private AuditEvent() { }

    public AuditEvent(Guid companyId, Guid actorUserId, string actorRoleSnapshot, string actionType,
        string entityType, Guid entityId, string? reason = null, string? correlationId = null,
        string? sourceReference = null)
        : base(companyId)
    {
        if (actorUserId == Guid.Empty) throw new ArgumentException("ActorUserId is required.", nameof(actorUserId));
        if (string.IsNullOrWhiteSpace(actionType)) throw new ArgumentException("ActionType is required.", nameof(actionType));
        if (string.IsNullOrWhiteSpace(entityType)) throw new ArgumentException("EntityType is required.", nameof(entityType));
        ActorUserId = actorUserId;
        ActorRoleSnapshot = actorRoleSnapshot ?? string.Empty;
        ActionType = actionType.Trim();
        EntityType = entityType.Trim();
        EntityId = entityId;
        Reason = reason;
        CorrelationId = correlationId;
        SourceReference = sourceReference;
    }

    public void AddDetail(string fieldName, string? oldValue, string? newValue, SensitivityLevel level = SensitivityLevel.Normal)
    {
        Details.Add(new AuditEventDetail(Id, fieldName, oldValue, newValue, level));
    }

    public void SetHashes(string? previousHash, string eventHash)
    {
        PreviousHash = previousHash;
        EventHash = eventHash;
    }

    public void MarkArchived() => ArchiveStatus = "Archived";
}

public class AuditEventDetail : Entity
{
    public Guid AuditEventId { get; private set; }
    public string FieldName { get; private set; } = string.Empty;
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }
    public SensitivityLevel SensitivityLevel { get; private set; } = SensitivityLevel.Normal;

    private AuditEventDetail() { }

    public AuditEventDetail(Guid auditEventId, string fieldName, string? oldValue, string? newValue, SensitivityLevel level)
    {
        if (auditEventId == Guid.Empty) throw new ArgumentException("AuditEventId is required.", nameof(auditEventId));
        if (string.IsNullOrWhiteSpace(fieldName)) throw new ArgumentException("FieldName is required.", nameof(fieldName));
        AuditEventId = auditEventId;
        FieldName = fieldName.Trim();
        OldValue = oldValue;
        NewValue = newValue;
        SensitivityLevel = level;
    }
}