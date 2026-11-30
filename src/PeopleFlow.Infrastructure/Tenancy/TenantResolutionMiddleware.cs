using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PeopleFlow.Domain.Identity;
using PeopleFlow.Infrastructure.Persistence;

namespace PeopleFlow.Infrastructure.Tenancy;

public sealed class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        if (context.User?.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? context.User.FindFirstValue("sub");
            if (Guid.TryParse(userIdClaim, out var userId))
            {
                var memberships = await db.CompanyMemberships
                    .AsNoTracking()
                    .Where(m => m.UserId == userId && m.IsActive)
                    .ToListAsync(context.RequestAborted);

                Guid? selected = null;
                if (context.Request.Headers.TryGetValue("X-Company-Id", out var header) &&
                    Guid.TryParse(header.ToString(), out var requested) &&
                    memberships.Any(m => m.CompanyId == requested))
                {
                    selected = requested;
                }
                else
                {
                    selected = memberships.FirstOrDefault()?.CompanyId;
                }

                if (selected.HasValue)
                {
                    var membership = memberships.First(m => m.CompanyId == selected.Value);
                    context.Items["pf:CompanyId"] = selected.Value;
                    context.Items["pf:MembershipId"] = membership.Id;
                    context.Items["pf:Role"] = membership.Role.ToString();
                }
            }
        }

        await _next(context);
    }
}