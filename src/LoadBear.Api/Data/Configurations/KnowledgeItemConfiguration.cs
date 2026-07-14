using LoadBear.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LoadBear.Api.Data.Configurations;

public class KnowledgeItemConfiguration : IEntityTypeConfiguration<KnowledgeItem>
{
    public void Configure(EntityTypeBuilder<KnowledgeItem> builder)
    {
        builder.ToTable("KnowledgeItems");

        builder.HasKey(k => k.Id);

        builder.Property(k => k.Title)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(k => k.Description)
            .HasMaxLength(1000);

        builder.Property(k => k.OwnerName)
            .IsRequired()
            .HasMaxLength(80);

        builder.Property(k => k.ImpactLevel)
            .IsRequired();

        builder.Property(k => k.DepartureRisk)
            .IsRequired();

        builder.Property(k => k.BackupCoverage)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(k => k.RiskScore)
            .IsRequired();

        builder.Property(k => k.RiskLevel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(k => k.Notes)
            .HasMaxLength(1000);

        builder.Property(k => k.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(k => k.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(k => k.UpdatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Backs the default registry sort (active items, riskiest first) — PRD Section 7.3.
        builder.HasIndex(k => new { k.IsActive, k.RiskScore });

        builder.HasOne(k => k.Team)
            .WithMany(t => t.KnowledgeItems)
            .HasForeignKey(k => k.TeamId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(k => k.CreatedByUser)
            .WithMany(u => u.KnowledgeItems)
            .HasForeignKey(k => k.CreatedByUserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
