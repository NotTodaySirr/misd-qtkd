using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using QTKD.Api.Entities;

namespace QTKD.Api.DTOs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class CreateCustomerRequest
{
    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(300)]
    public string Address { get; init; } = string.Empty;

    [StringLength(30)]
    public string? TaxCode { get; init; }

    [StringLength(150)]
    public string? Representative { get; init; }

    [StringLength(250)]
    public string? ContactInfo { get; init; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateCustomerRequest : CreateCustomerRequest
{
    [Required, EnumDataType(typeof(CustomerStatus))]
    public CustomerStatus? Status { get; init; }
}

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
