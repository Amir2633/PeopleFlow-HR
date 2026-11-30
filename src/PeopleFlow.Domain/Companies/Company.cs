using PeopleFlow.Domain.Common;

namespace PeopleFlow.Domain.Companies;

public enum CompanyStatus { Active, Suspended, Archived }

public class Company : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string? LegalName { get; private set; }
    public string CountryCode { get; private set; } = "SA";
    public string TimeZoneId { get; private set; } = "Asia/Riyadh";
    public string DefaultCulture { get; private set; } = "ar";
    public CompanyStatus Status { get; private set; } = CompanyStatus.Active;
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private Company() { }

    public Company(string name, string countryCode = "SA", string timeZoneId = "Asia/Riyadh", string defaultCulture = "ar")
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Company name is required.", nameof(name));
        Name = name.Trim();
        CountryCode = string.IsNullOrWhiteSpace(countryCode) ? "SA" : countryCode.Trim();
        TimeZoneId = string.IsNullOrWhiteSpace(timeZoneId) ? "Asia/Riyadh" : timeZoneId.Trim();
        DefaultCulture = string.IsNullOrWhiteSpace(defaultCulture) ? "ar" : defaultCulture.Trim();
    }

    public void Archive() => Status = CompanyStatus.Archived;
}