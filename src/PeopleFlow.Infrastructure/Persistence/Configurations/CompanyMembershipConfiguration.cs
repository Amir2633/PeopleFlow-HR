using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeopleFlow.Domain.Identity;

namespace PeopleFlow.Infrastructure.Persistence.Configurations;

public class CompanyMembershipConfiguration : IEntityTypeConfiguration<CompanyMembership>
{
    public void Configure(EntityTypeBuilder<CompanyMembership> builder)
    {
        builder.ToTable("CompanyMemberships");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.GrantedAtUtc).IsRequired();
        builder.HasIndex(x => new { x.UserId, x.CompanyId }).IsUnique();
        builder.HasIndex(x => x.CompanyId);
    }
}