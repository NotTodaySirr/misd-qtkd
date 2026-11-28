namespace QTKD.Api.Entities;

public class PriceList
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly EffectiveDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public PriceListStatus Status { get; set; } = PriceListStatus.Draft;
    public DateTime CreatedAt { get; set; }

    public ICollection<PriceItem> Items { get; set; } = new List<PriceItem>();
}
