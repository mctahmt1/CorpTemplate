using CorpTemplate.Domain.Entities;
using CorpTemplate.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CorpTemplate.Infrastructure.Persistence.Repositories;

public sealed class ManagedUserRepository : Repository<ManagedUser>, IManagedUserRepository
{
    private readonly AppDbContext _dbContext;

    public ManagedUserRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public override async Task<ManagedUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ManagedUsers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
