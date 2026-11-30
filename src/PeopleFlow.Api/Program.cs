using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PeopleFlow.Application.Abstractions;
using PeopleFlow.Application.Companies;
using PeopleFlow.Contracts.Audit;
using PeopleFlow.Contracts.Common;
using PeopleFlow.Contracts.Companies;
using PeopleFlow.Contracts.Identity;
using PeopleFlow.Contracts.Companies;
using PeopleFlow.Contracts.Identity;
using PeopleFlow.Infrastructure.Auditing;
using PeopleFlow.Infrastructure.Persistence;
using PeopleFlow.Infrastructure.Security;
using PeopleFlow.Infrastructure.Shared;
using PeopleFlow.Infrastructure.Tenancy;
using PeopleFlow.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Database
var connectionString = builder.Configuration.GetConnectionString("peopleflowdb")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=PeopleFlowHR;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

// Identity + API endpoints (cookie + bearer schemes registered as Identity.Application / Identity.Bearer)
builder.Services.AddIdentityApiEndpoints<IdentityUser<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Smart scheme: cookie for browser/BFF, bearer for MAUI dev clients.
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Smart";
    options.DefaultChallengeScheme = "Smart";
})
.AddPolicyScheme("Smart", "Smart", options =>
{
    options.ForwardDefaultSelector = ctx =>
        ctx.Request.Headers.ContainsKey("Authorization") ? "Identity.Bearer" : "Identity.Application";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());
});

// HttpContext + tenancy
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddScoped<ITenantContext, HttpTenantContext>();

// Application + infrastructure services
builder.Services.AddScoped<ICompanyRepository, PeopleFlow.Infrastructure.Persistence.CompanyRepository>();
builder.Services.AddScoped<ICompanyMembershipRepository, PeopleFlow.Infrastructure.Persistence.CompanyMembershipRepository>();
builder.Services.AddScoped<IAuditRepository, PeopleFlow.Infrastructure.Persistence.AuditRepository>();
builder.Services.AddScoped<IAuditWriter, AuditWriter>();
builder.Services.AddScoped<IUnitOfWork, PeopleFlow.Infrastructure.Persistence.UnitOfWork>();
builder.Services.AddSingleton<IClock, PeopleFlow.Infrastructure.Shared.SystemClock>();
builder.Services.AddSingleton<Microsoft.AspNetCore.Identity.IEmailSender<IdentityUser<Guid>>, PeopleFlow.Infrastructure.Security.NoOpEmailSender>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});

builder.Services.AddScoped<CreateCompanyUseCase>();

// OpenAPI
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(p => p
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowed(_ => true));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await PeopleFlow.Infrastructure.Seeding.DatabaseSeeder.SeedAsync(app.Services);
}

app.UseCors();
app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapDefaultEndpoints();

// Identity API endpoints (register/login/refresh) for MAUI + web.
app.MapGroup("/api/v1/auth").MapIdentityApi<IdentityUser<Guid>>();

// Version
app.MapGet("/api/v1/version", () => Results.Ok(new { name = "PeopleFlow HR", version = "0.1.0-foundation" }))
    .AllowAnonymous();

// Me
app.MapGet("/api/v1/me", async (ICurrentUser current, ITenantContext tenant, ICompanyMembershipRepository memberships) =>
{
    if (!current.IsAuthenticated) return Results.Unauthorized();
    var ms = await memberships.ListByUserAsync(current.UserId);
    var list = ms.Select(m => new CompanyMembershipDto(m.CompanyId, string.Empty, m.Role.ToString(), m.IsActive)).ToList();
    return Results.Ok(new MeResponse(current.UserId, current.Email ?? string.Empty, current.DisplayName, list));
})
.RequireAuthorization();

// Create company (platform scope)
app.MapPost("/api/v1/companies", async (CreateCompanyRequest request, CreateCompanyUseCase useCase) =>
{
    try
    {
        var result = await useCase.ExecuteAsync(new CreateCompanyCommand(request.Name, request.CountryCode, request.TimeZoneId, request.DefaultCulture));
        return Results.Created($"/api/v1/companies/{result.Id}", result);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Forbid();
    }
})
.RequireAuthorization();

// Get company
app.MapGet("/api/v1/companies/{id:guid}", async (Guid id, ICompanyRepository companies) =>
{
    var c = await companies.GetByIdAsync(id);
    if (c is null) return Results.NotFound();
    return Results.Ok(new CompanyResponse(c.Id, c.Name, c.LegalName, c.CountryCode, c.TimeZoneId, c.DefaultCulture, c.Status.ToString(), c.CreatedAtUtc));
})
.RequireAuthorization();

// Audit events (read-only; no update/delete endpoints exist)
app.MapGet("/api/v1/audit/events", async (ICurrentUser current, ITenantContext tenant, IAuditRepository audit, int page = 1, int pageSize = 50) =>
{
    if (!current.Permissions.Contains(PeopleFlow.Contracts.Common.Permissions.AuditView)) return Results.Forbid();
    if (tenant.CompanyId is null) return Results.Forbid();
    var events = await audit.ListByCompanyAsync(tenant.CompanyId.Value, page, pageSize);
    var dtos = events.Select(e => new AuditEventDto(
        e.Id, e.CompanyId, e.ActorUserId, e.ActorRoleSnapshot, e.ActionType, e.EntityType, e.EntityId,
        e.OccurredAtUtc, e.Reason, e.Outcome.ToString(), e.CorrelationId, e.SourceReference,
        e.PreviousHash, e.EventHash, e.ArchiveStatus,
        e.Details.Select(d => new AuditEventDetailDto(d.FieldName, d.OldValue, d.NewValue, d.SensitivityLevel.ToString())).ToList())).ToList();
    return Results.Ok(dtos);
})
.RequireAuthorization();

app.Run();