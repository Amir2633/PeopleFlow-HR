using PeopleFlow.Domain.Companies;

namespace PeopleFlow.Domain.Tests;

public class CompanyTests
{
    [Fact]
    public void Constructor_RequiresName()
    {
        Assert.Throws<ArgumentException>(() => new Company("   "));
    }

    [Fact]
    public void Constructor_TrimsAndDefaults()
    {
        var c = new Company("  Acme  ");
        Assert.Equal("Acme", c.Name);
        Assert.Equal("SA", c.CountryCode);
        Assert.Equal("Asia/Riyadh", c.TimeZoneId);
        Assert.Equal("ar", c.DefaultCulture);
        Assert.Equal(CompanyStatus.Active, c.Status);
    }

    [Fact]
    public void Archive_SetsStatus()
    {
        var c = new Company("Acme");
        c.Archive();
        Assert.Equal(CompanyStatus.Archived, c.Status);
    }
}