using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PeopleFlow.Domain.Companies;
using PeopleFlow.Domain.Identity;
using PeopleFlow.Infrastructure.Persistence;

namespace PeopleFlow.Infrastructure.Seeding;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider sp, CancellationToken ct = default)
    {
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync(ct);

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        // Ensure roles exist (for Identity UI only; authorization uses permissions/claims).
        foreach (var roleName in new[] { "SuperAdmin", "CompanyAdmin", "HrSpecialist", "HrManager", "DepartmentManager", "Employee" })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
        }

        if (await db.Companies.AnyAsync(ct)) return; // already seeded

        var company = new Company("PeopleFlow Demo Co", "SA", "Asia/Riyadh", "ar");
        db.Companies.Add(company);
        await db.SaveChangesAsync(ct);

        var defaultPassword = sp.GetRequiredService<IConfiguration>()["Seed:DefaultPassword"] ?? "DemoPass123!";

        var users = new (string Email, string Role, CompanyRole CompanyRole, string[] Permissions)[]
        {
            ("hr@demo.local", "HrSpecialist", CompanyRole.HrSpecialist, new[] { "Employees.View","Employees.Create","Employees.Update","Employees.Archive","Imports.Create","Imports.Process","Imports.ResolveIdentity","Imports.SelectFieldSource","Imports.Commit","Attendance.Import","Attendance.Review","Attendance.Adjust","Attendance.Finalize","Leaves.Manage","Audit.View" }),
            ("manager@demo.local", "HrManager", CompanyRole.HrManager, new[] { "Employees.View","Audit.View","Audit.Review","Audit.Flag","Audit.ViewSensitive","Attendance.Review","Leaves.Manage","Leaves.Approve" }),
            ("deptmanager@demo.local", "DepartmentManager", CompanyRole.DepartmentManager, new[] { "Employees.View","Leaves.Approve" }),
            ("employee1@demo.local", "Employee", CompanyRole.Employee, new[] { "Leaves.ViewOwn","Leaves.RequestOwn" }),
            ("employee2@demo.local", "Employee", CompanyRole.Employee, new[] { "Leaves.ViewOwn","Leaves.RequestOwn" }),
        };

        foreach (var (email, role, companyRole, permissions) in users)
        {
            var user = new IdentityUser<Guid> { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, defaultPassword);
            if (!result.Succeeded) continue;
            await userManager.AddToRoleAsync(user, role);
            foreach (var p in permissions)
                await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("permission", p));

            db.CompanyMemberships.Add(new CompanyMembership(company.Id, user.Id, companyRole));
        }
        await db.SaveChangesAsync(ct);
    }
}