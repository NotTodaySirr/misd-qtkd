using QTKD.Api.DTOs;

namespace QTKD.Api.Services;

public interface IContractService
{
    Task<IReadOnlyList<ContractResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ContractResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ContractResponse> CreateAsync(SaveContractRequest request, CancellationToken ct = default);
    Task<ContractResponse> UpdateAsync(Guid id, SaveContractRequest request, CancellationToken ct = default);
    Task<ContractResponse> SubmitAsync(Guid id, CancellationToken ct = default);
}
