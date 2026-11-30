namespace PeopleFlow.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    string? Email { get; }
    string? DisplayName { get; }
    bool IsAuthenticated { get; }
    IReadOnlyCollection<string> Permissions { get; }
}

public interface ITenantContext
{
    Guid? CompanyId { get; }
    Guid? MembershipId { get; }
    string? Role { get; }
    bool IsResolved { get; }
}