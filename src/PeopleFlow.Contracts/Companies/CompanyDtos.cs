namespace PeopleFlow.Contracts.Companies;

public sealed record CreateCompanyRequest(string Name, string? CountryCode, string? TimeZoneId, string? DefaultCulture);

public sealed record CompanyResponse(Guid Id, string Name, string? LegalName, string CountryCode, string TimeZoneId, string DefaultCulture, string Status, DateTime CreatedAtUtc);