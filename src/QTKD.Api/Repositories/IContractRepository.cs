using Microsoft.EntityFrameworkCore.Storage;
using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public interface IContractRepository
{
    Task<IReadOnlyList<Contract>> GetAllAsync(CancellationToken ct = default);
    Task<Contract?> GetByIdWithCustomerAsync(Guid id, CancellationToken ct = default);
    Task<IDbContextTransaction> BeginWriteTransactionAsync(CancellationToken ct = default);
    Task<Contract?> GetForUpdateAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Contract contract, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
