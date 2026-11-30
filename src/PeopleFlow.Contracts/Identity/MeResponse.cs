namespace PeopleFlow.Contracts.Identity;

public sealed record CompanyMembershipDto(Guid CompanyId, string CompanyName, string Role, bool IsActive);

public sealed record MeResponse(Guid UserId, string Email, string? DisplayName, IReadOnlyList<CompanyMembershipDto> Memberships);