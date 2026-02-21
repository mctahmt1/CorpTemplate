using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorpTemplate.Infrastructure.Persistence.Configurations;

public sealed class DailyRequestVisitorConfiguration : IEntityTypeConfiguration<DailyRequestVisitor>
{
    public void Configure(EntityTypeBuilder<DailyRequestVisitor> builder)
    {
        builder.ToTable("DailyRequestVisitors");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DateUtc).HasColumnType("date").IsRequired();
        builder.Property(x => x.Channel).HasMaxLength(30).IsRequired();
        builder.Property(x => x.VisitorHash).HasMaxLength(128).IsRequired();
        builder.Property(x => x.FirstSeenAt).IsRequired();

        builder.HasIndex(x => new { x.DateUtc, x.Channel, x.VisitorHash })
            .IsUnique()
            .HasDatabaseName("IX_DailyRequestVisitors_DateUtc_Channel_VisitorHash");
    }
}

