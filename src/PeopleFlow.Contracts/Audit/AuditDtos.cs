namespace PeopleFlow.Contracts.Audit;

public sealed record AuditEventDetailDto(string FieldName, string? OldValue, string? NewValue, string SensitivityLevel);

public sealed record AuditEventDto(
    Guid Id,
    Guid CompanyId,
    Guid ActorUserId,
    string ActorRoleSnapshot,
    string ActionType,
    string EntityType,
    Guid EntityId,
    DateTime OccurredAtUtc,
    string? Reason,
    string Outcome,
    string? CorrelationId,
    string? SourceReference,
    string? PreviousHash,
    string? EventHash,
    string ArchiveStatus,
    IReadOnlyList<AuditEventDetailDto> Details);