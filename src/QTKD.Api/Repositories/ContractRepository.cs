using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public sealed class ContractRepository(QtkdDbContext dbContext) : IContractRepository
{
    public async Task<IReadOnlyList<Contract>> GetAllAsync(CancellationToken ct = default)
    {
        return await dbContext.Contracts
            .AsNoTracking()
            .Include(c => c.Customer)
            .OrderBy(c => c.ContractNo)
            .ToListAsync(ct);
    }

    public async Task<Contract?> GetByIdWithCustomerAsync(Guid id, CancellationToken ct = default)
    {
        return await dbContext.Contracts
            .AsNoTracking()
            .Include(c => c.Customer)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }
}
