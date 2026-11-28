using QTKD.Api.DTOs;

namespace QTKD.Api.Services;

public interface IContractService
{
    Task<IReadOnlyList<ContractResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ContractResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
}
