namespace QTKD.Api.DTOs;

public sealed record CustomerResponse(
    Guid Id,
    string CustomerCode,
    string Name,
    string Address,
    string? TaxCode,
    string? Representative,
    string? ContactInfo,
    string Status,
    DateTime CreatedAt);
