using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorpTemplate.Infrastructure.Persistence.Configurations;

public sealed class ManagedUserConfiguration : IEntityTypeConfiguration<ManagedUser>
{
    public void Configure(EntityTypeBuilder<ManagedUser> builder)
    {
        builder.ToTable("ManagedUsers");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30);

        builder.HasIndex(x => x.Email)
            .HasDatabaseName("IX_ManagedUsers_Email")
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}
