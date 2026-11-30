namespace PeopleFlow.Domain.Common;

public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
}

public abstract class TenantOwnedEntity : Entity
{
    public Guid CompanyId { get; protected set; }

    protected TenantOwnedEntity() { }

    protected TenantOwnedEntity(Guid companyId)
    {
        if (companyId == Guid.Empty) throw new ArgumentException("CompanyId is required.", nameof(companyId));
        CompanyId = companyId;
    }
}