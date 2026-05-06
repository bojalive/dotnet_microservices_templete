using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReportService.Domain.Entities;

namespace ReportService.Infrastructure.Data.Configurations;

public class DailySnapshotConfiguration : IEntityTypeConfiguration<DailySnapshot>
{
    public void Configure(EntityTypeBuilder<DailySnapshot> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.MetricKey).IsRequired().HasMaxLength(100);
        builder.Ignore(s => s.DomainEvents);

        builder.HasIndex(s => new { s.Date, s.MetricKey }).IsUnique();
        builder.HasIndex(s => s.MetricKey);
    }
}
