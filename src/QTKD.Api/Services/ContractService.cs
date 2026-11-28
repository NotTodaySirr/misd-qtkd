using QTKD.Api.DTOs;
using QTKD.Api.Entities;
using QTKD.Api.Exceptions;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class ContractService(IContractRepository contractRepository) : IContractService
{
    public async Task<IReadOnlyList<ContractResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var contracts = await contractRepository.GetAllAsync(ct);
        return contracts.Select(MapToResponse).ToList();
    }

    public async Task<ContractResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var contract = await contractRepository.GetByIdWithCustomerAsync(id, ct)
            ?? throw new EntityNotFoundException("Contract", id);

        return MapToResponse(contract);
    }

    private static ContractResponse MapToResponse(Contract contract) =>
        new(
            contract.Id,
            contract.ContractNo,
            contract.CustomerId,
            contract.Customer.Name,
            contract.StartDate,
            contract.EndDate,
            contract.Value,
            contract.PaymentTerms,
            contract.ServiceTerms,
            contract.AttachmentRef,
            contract.Status.ToString(),
            contract.CreatedAt,
            contract.UpdatedAt);
}
