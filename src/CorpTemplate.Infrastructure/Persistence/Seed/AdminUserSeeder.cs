using CorpTemplate.Domain.Authorization;
using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CorpTemplate.Infrastructure.Persistence.Seed;

public sealed class AdminUserSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AdminSeedOptions _options;
    private readonly ILogger<AdminUserSeeder> _logger;

    public AdminUserSeeder(
        AppDbContext dbContext,
        IPasswordHasher passwordHasher,
        IOptions<AdminSeedOptions> options,
        ILogger<AdminUserSeeder> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Email) || string.IsNullOrWhiteSpace(_options.Password))
        {
            _logger.LogWarning("Admin seed skipped because email or password is empty.");
            return;
        }

        var normalizedEmail = _options.Email.Trim().ToLowerInvariant();
        var displayName = string.IsNullOrWhiteSpace(_options.DisplayName)
            ? "System Admin"
            : _options.DisplayName.Trim();

        var adminRole = await _dbContext.Roles.FirstOrDefaultAsync(
            x => x.Name == RoleNames.Admin,
            cancellationToken);

        if (adminRole is null)
        {
            adminRole = new Role
            {
                Name = RoleNames.Admin
            };
            await _dbContext.Roles.AddAsync(adminRole, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var adminUser = await _dbContext.Users
            .Include(x => x.UserRoles)
            .FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        if (adminUser is null)
        {
            adminUser = new User
            {
                Email = normalizedEmail,
                DisplayName = displayName,
                PasswordHash = _passwordHasher.Hash(_options.Password),
                IsActive = true
            };
            adminUser.UserRoles.Add(new UserRole
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                Role = adminRole
            });

            await _dbContext.Users.AddAsync(adminUser, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Seed admin user created: {Email}", normalizedEmail);
            return;
        }

        var hasAdminRole = adminUser.UserRoles.Any(x => x.RoleId == adminRole.Id);
        if (!hasAdminRole)
        {
            adminUser.UserRoles.Add(new UserRole
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id
            });
        }

        if (string.IsNullOrWhiteSpace(adminUser.DisplayName))
        {
            adminUser.DisplayName = displayName;
        }

        adminUser.IsActive = true;
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seed admin user already exists and validated: {Email}", normalizedEmail);
    }
}
