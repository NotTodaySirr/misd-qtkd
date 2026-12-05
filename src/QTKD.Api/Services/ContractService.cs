using QTKD.Api.DTOs;
using QTKD.Api.Entities;
using QTKD.Api.Exceptions;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class ContractService(
    IContractRepository contractRepository,
    ICustomerRepository customerRepository) : IContractService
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

    public async Task<ContractResponse> CreateAsync(SaveContractRequest request, CancellationToken ct = default)
    {
        ValidateDraft(request);
        await using var transaction = await contractRepository.BeginWriteTransactionAsync(ct);
        var customer = await GetActiveCustomerAsync(request.CustomerId.GetValueOrDefault(), ct);

        var id = Guid.NewGuid();
        var contract = new Contract
        {
            Id = id,
            ContractNo = $"HD-{DateTime.UtcNow.Year}-{id:N}".ToUpperInvariant(),
            Status = ContractStatus.Draft
        };
        ApplyDraft(contract, request, customer);
        await contractRepository.AddAsync(contract, ct);
        await transaction.CommitAsync(ct);
        return MapToResponse(contract);
    }

    public async Task<ContractResponse> UpdateAsync(Guid id, SaveContractRequest request, CancellationToken ct = default)
    {
        await using var transaction = await contractRepository.BeginWriteTransactionAsync(ct);
        var contract = await contractRepository.GetForUpdateAsync(id, ct)
            ?? throw new EntityNotFoundException("Contract", id);

        if (contract.Status is not (ContractStatus.Draft or ContractStatus.RevisionRequested))
        {
            throw new BusinessRuleException("CTR-01: Only Draft and RevisionRequested contracts can be edited.");
        }

        ValidateDraft(request);
        var customer = await GetActiveCustomerAsync(request.CustomerId.GetValueOrDefault(), ct);
        ApplyDraft(contract, request, customer);
        contract.Status = ContractStatus.Draft;
        contract.UpdatedAt = GetUpdateTimestamp();
        await contractRepository.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return MapToResponse(contract);
    }

    public async Task<ContractResponse> SubmitAsync(Guid id, CancellationToken ct = default)
    {
        await using var transaction = await contractRepository.BeginWriteTransactionAsync(ct);
        var contract = await contractRepository.GetForUpdateAsync(id, ct)
            ?? throw new EntityNotFoundException("Contract", id);

        if (contract.Status != ContractStatus.Draft)
        {
            throw new BusinessRuleException($"Only a Draft contract can be submitted. Current status: {contract.Status}.");
        }

        var customer = await customerRepository.GetForContractAsync(contract.CustomerId, ct);
        var errors = new Dictionary<string, string[]>();
        if (customer?.Status != CustomerStatus.Active)
        {
            errors["customerId"] = ["An active customer is required."];
        }

        if (contract.StartDate is null)
        {
            errors["startDate"] = ["Start date is required to submit."];
        }
        if (contract.EndDate is null)
        {
            errors["endDate"] = ["End date is required to submit."];
        }
        else if (contract.StartDate > contract.EndDate)
        {
            errors["endDate"] = ["End date must be on or after start date."];
        }

        if (string.IsNullOrWhiteSpace(contract.AttachmentRef))
        {
            errors["attachmentRef"] = ["An attachment reference is required to submit."];
        }

        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors, "CTR-02: The contract is not ready to submit.");
        }

        contract.Status = ContractStatus.PendingApproval;
        contract.UpdatedAt = GetUpdateTimestamp();
        await contractRepository.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return MapToResponse(contract);
    }

    private async Task<Customer> GetActiveCustomerAsync(Guid id, CancellationToken ct)
    {
        var customer = await customerRepository.GetForContractAsync(id, ct);
        if (customer?.Status != CustomerStatus.Active)
        {
            throw new DomainValidationException("customerId", "An active customer is required.");
        }

        return customer;
    }

    private static void ValidateDraft(SaveContractRequest request)
    {
        if ((request.StartDate is null) != (request.EndDate is null))
        {
            var missingDate = request.StartDate is null ? "startDate" : "endDate";
            throw new DomainValidationException(missingDate, "Supply both dates or leave both empty.");
        }
        if (request.StartDate > request.EndDate)
        {
            throw new DomainValidationException("endDate", "End date must be on or after start date.");
        }
        if (request.Value is decimal value &&
            (value < 0 || value > 9999999999999999m || decimal.Truncate(value) != value))
        {
            throw new DomainValidationException("value", "Contract value must be a nonnegative whole VND amount with at most 16 digits.");
        }
    }

    private static void ApplyDraft(Contract contract, SaveContractRequest request, Customer customer)
    {
        contract.CustomerId = customer.Id;
        contract.Customer = customer;
        contract.StartDate = request.StartDate;
        contract.EndDate = request.EndDate;
        contract.Value = request.Value;
        contract.PaymentTerms = request.PaymentTerms?.Trim();
        contract.ServiceTerms = request.ServiceTerms?.Trim();
        contract.AttachmentRef = request.AttachmentRef?.Trim();
    }

    private static DateTime GetUpdateTimestamp()
    {
        // Match PostgreSQL's microsecond resolution in the write response and subsequent reads.
        var now = DateTime.UtcNow;
        return now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMicrosecond));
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
