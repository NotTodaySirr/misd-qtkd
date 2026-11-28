namespace QTKD.Api.DTOs;

public sealed record ContractResponse(
    Guid Id,
    string ContractNo,
    Guid CustomerId,
    string CustomerName,
    DateOnly? StartDate,
    DateOnly? EndDate,
    decimal? Value,
    string? PaymentTerms,
    string? ServiceTerms,
    string? AttachmentRef,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
