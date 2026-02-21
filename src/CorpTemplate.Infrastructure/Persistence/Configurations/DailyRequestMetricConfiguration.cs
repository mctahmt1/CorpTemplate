using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorpTemplate.Infrastructure.Persistence.Configurations;

public sealed class DailyRequestMetricConfiguration : IEntityTypeConfiguration<DailyRequestMetric>
{
    public void Configure(EntityTypeBuilder<DailyRequestMetric> builder)
    {
        builder.ToTable("DailyRequestMetrics");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DateUtc).HasColumnType("date").IsRequired();
        builder.Property(x => x.Channel).HasMaxLength(30).IsRequired();
        builder.Property(x => x.TotalRequests).IsRequired();
        builder.Property(x => x.FailedRequests).IsRequired();
        builder.Property(x => x.UniqueVisitors).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();

        builder.HasIndex(x => new { x.DateUtc, x.Channel })
            .IsUnique()
            .HasDatabaseName("IX_DailyRequestMetrics_DateUtc_Channel");
    }
}

