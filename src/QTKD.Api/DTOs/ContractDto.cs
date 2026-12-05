using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace QTKD.Api.DTOs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class SaveContractRequest
{
    [Required]
    public Guid? CustomerId { get; init; }

    public DateOnly? StartDate { get; init; }
    public DateOnly? EndDate { get; init; }
    public decimal? Value { get; init; }

    [StringLength(1000)]
    public string? PaymentTerms { get; init; }

    [StringLength(2000)]
    public string? ServiceTerms { get; init; }

    [StringLength(500)]
    public string? AttachmentRef { get; init; }
}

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
