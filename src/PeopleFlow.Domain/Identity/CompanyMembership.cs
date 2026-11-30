using PeopleFlow.Domain.Common;

namespace PeopleFlow.Domain.Identity;

public enum CompanyRole
{
    SuperAdmin,
    CompanyAdmin,
    HrSpecialist,
    HrManager,
    DepartmentManager,
    Employee
}

public class CompanyMembership : TenantOwnedEntity
{
    public Guid UserId { get; private set; }
    public CompanyRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime GrantedAtUtc { get; private set; } = DateTime.UtcNow;

    private CompanyMembership() { }

    public CompanyMembership(Guid companyId, Guid userId, CompanyRole role) : base(companyId)
    {
        if (userId == Guid.Empty) throw new ArgumentException("UserId is required.", nameof(userId));
        UserId = userId;
        Role = role;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}