namespace QTKD.Api.DTOs;

public sealed record PriceItemResponse(
    Guid Id,
    string ServiceCode,
    string? ServiceName,
    string? Unit,
    decimal UnitPrice);

public sealed record PriceListResponse(
    Guid Id,
    string Name,
    DateOnly EffectiveDate,
    DateOnly? ExpiryDate,
    string Status,
    DateTime CreatedAt,
    IReadOnlyList<PriceItemResponse> Items);
