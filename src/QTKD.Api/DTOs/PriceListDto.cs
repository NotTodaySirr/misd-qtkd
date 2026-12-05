using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace QTKD.Api.DTOs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CreatePriceListRequest
{
    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public DateOnly? EffectiveDate { get; init; }

    public DateOnly? ExpiryDate { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CreatePriceItemRequest
{
    [Required, StringLength(50)]
    public string ServiceCode { get; init; } = string.Empty;

    [StringLength(200)]
    public string? ServiceName { get; init; }

    [StringLength(50)]
    public string? Unit { get; init; }

    public decimal UnitPrice { get; init; }
}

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
