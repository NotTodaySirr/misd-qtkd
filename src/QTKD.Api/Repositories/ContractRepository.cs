using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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

    public Task<IDbContextTransaction> BeginWriteTransactionAsync(CancellationToken ct = default) =>
        dbContext.Database.BeginTransactionAsync(ct);

    public async Task<Contract?> GetForUpdateAsync(Guid id, CancellationToken ct = default)
    {
        // Materialize directly so EF can track the locked row without composing over the SQL.
        var contracts = await dbContext.Contracts
            .FromSql($"""SELECT * FROM "Contracts" WHERE "Id" = {id} FOR UPDATE""")
            .ToListAsync(ct);
        return contracts.SingleOrDefault();
    }

    public async Task AddAsync(Contract contract, CancellationToken ct = default)
    {
        dbContext.Contracts.Add(contract);
        await SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default) =>
        await dbContext.SaveChangesAsync(ct);
}
