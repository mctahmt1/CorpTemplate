using CorpTemplate.Domain.Entities;
using CorpTemplate.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorpTemplate.Infrastructure.Persistence.Configurations;

public sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions");
        builder.HasKey(x => new { x.RoleId, x.PermissionId });

        builder.HasData(
            IdentitySeedData.Permissions.Select(x => new RolePermission
            {
                RoleId = IdentitySeedData.AdminRoleId,
                PermissionId = x.Id
            }));
    }
}
