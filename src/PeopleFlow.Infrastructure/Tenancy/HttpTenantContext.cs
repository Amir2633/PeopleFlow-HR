using Microsoft.AspNetCore.Http;
using PeopleFlow.Application.Abstractions;

namespace PeopleFlow.Infrastructure.Tenancy;

public sealed class HttpTenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _accessor;

    public HttpTenantContext(IHttpContextAccessor accessor) => _accessor = accessor;

    public Guid? CompanyId => _accessor.HttpContext?.Items["pf:CompanyId"] as Guid?;
    public Guid? MembershipId => _accessor.HttpContext?.Items["pf:MembershipId"] as Guid?;
    public string? Role => _accessor.HttpContext?.Items["pf:Role"] as string;
    public bool IsResolved => CompanyId.HasValue;
}