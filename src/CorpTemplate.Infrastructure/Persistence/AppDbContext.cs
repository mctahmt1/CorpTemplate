using CorpTemplate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<LocalizationSettings> LocalizationSettings => Set<LocalizationSettings>();
    public DbSet<DailyRequestMetric> DailyRequestMetrics => Set<DailyRequestMetric>();
    public DbSet<DailyRequestVisitor> DailyRequestVisitors => Set<DailyRequestVisitor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<RefreshToken>().HasQueryFilter(x => !x.User.IsDeleted);
        modelBuilder.Entity<PasswordResetToken>().HasQueryFilter(x => !x.User.IsDeleted);
        modelBuilder.Entity<UserRole>().HasQueryFilter(x => !x.User.IsDeleted);
    }
}
