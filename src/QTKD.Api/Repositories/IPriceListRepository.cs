using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public interface IPriceListRepository
{
    Task<IReadOnlyList<PriceList>> GetAllWithItemsAsync(CancellationToken ct = default);
    Task<PriceList?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task<PriceItem?> GetItemAsync(Guid priceListId, Guid itemId, CancellationToken ct = default);
    Task AddAsync(PriceList priceList, CancellationToken ct = default);
    Task AddItemAsync(PriceItem item, CancellationToken ct = default);
}
