using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PeopleFlow.Domain.Auditing;

namespace PeopleFlow.Infrastructure.Persistence.Configurations;

public class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        builder.ToTable("AuditEvents");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ActorUserId).IsRequired();
        builder.Property(x => x.ActorRoleSnapshot).HasMaxLength(512);
        builder.Property(x => x.ActionType).HasMaxLength(128).IsRequired();
        builder.Property(x => x.EntityType).HasMaxLength(128).IsRequired();
        builder.Property(x => x.EntityId).IsRequired();
        builder.Property(x => x.OccurredAtUtc).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(2000);
        builder.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.CorrelationId).HasMaxLength(128);
        builder.Property(x => x.SourceReference).HasMaxLength(512);
        builder.Property(x => x.PreviousHash).HasMaxLength(128);
        builder.Property(x => x.EventHash).HasMaxLength(128);
        builder.Property(x => x.ArchiveStatus).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.CompanyId, x.OccurredAtUtc });
        builder.HasIndex(x => new { x.CompanyId, x.EntityType, x.EntityId });
        builder.HasMany(x => x.Details).WithOne().HasForeignKey(d => d.AuditEventId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class AuditEventDetailConfiguration : IEntityTypeConfiguration<AuditEventDetail>
{
    public void Configure(EntityTypeBuilder<AuditEventDetail> builder)
    {
        builder.ToTable("AuditEventDetails");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FieldName).HasMaxLength(128).IsRequired();
        builder.Property(x => x.OldValue).HasMaxLength(4000);
        builder.Property(x => x.NewValue).HasMaxLength(4000);
        builder.Property(x => x.SensitivityLevel).HasConversion<string>().HasMaxLength(32);
    }
}