using System.Text.Json;
using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CorpTemplate.Infrastructure.Persistence.Configurations;

public sealed class LocalizationSettingsConfiguration : IEntityTypeConfiguration<LocalizationSettings>
{
    private static readonly Guid SeedId = Guid.Parse("f57ca763-2be4-4a31-a11c-211eafbc48aa");

    public void Configure(EntityTypeBuilder<LocalizationSettings> builder)
    {
        var listConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>());

        var listComparer = new ValueComparer<List<string>>(
            (left, right) =>
                (left ?? new List<string>()).SequenceEqual(right ?? new List<string>(), StringComparer.OrdinalIgnoreCase),
            list => (list ?? new List<string>())
                .Aggregate(0, (acc, item) => HashCode.Combine(acc, item.ToLowerInvariant().GetHashCode())),
            list => (list ?? new List<string>()).ToList());

        builder.ToTable("LocalizationSettings");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DefaultCulture)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.EnabledCultures)
            .HasConversion(listConverter)
            .Metadata.SetValueComparer(listComparer);

        builder.Property(x => x.EnabledCultures)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(x => x.UseLanguagePrefixWhenMultiple)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.HasData(new LocalizationSettings
        {
            Id = SeedId,
            DefaultCulture = "tr-TR",
            EnabledCultures = new List<string> { "tr-TR" },
            UseLanguagePrefixWhenMultiple = true
        });
    }
}
