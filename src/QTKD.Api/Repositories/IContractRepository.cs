using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public interface IContractRepository
{
    Task<IReadOnlyList<Contract>> GetAllAsync(CancellationToken ct = default);
    Task<Contract?> GetByIdWithCustomerAsync(Guid id, CancellationToken ct = default);
}
