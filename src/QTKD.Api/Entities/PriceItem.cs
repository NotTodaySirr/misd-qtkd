namespace QTKD.Api.Entities;

public class PriceItem
{
    public Guid Id { get; set; }
    public Guid PriceListId { get; set; }
    public string ServiceCode { get; set; } = string.Empty;
    public string? ServiceName { get; set; }
    public string? Unit { get; set; }
    public decimal UnitPrice { get; set; }

    public PriceList PriceList { get; set; } = null!;
}
