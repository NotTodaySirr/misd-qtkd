using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public sealed class PriceListRepository(QtkdDbContext dbContext) : IPriceListRepository
{
    public async Task<IReadOnlyList<PriceList>> GetAllWithItemsAsync(CancellationToken ct = default)
    {
        return await dbContext.PriceLists
            .AsNoTracking()
            .Include(p => p.Items)
            .OrderBy(p => p.EffectiveDate)
            .ThenBy(p => p.Name)
            .ToListAsync(ct);
    }

    public Task<PriceList?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default) =>
        dbContext.PriceLists.AsNoTracking()
            .Include(p => p.Items)
            .SingleOrDefaultAsync(p => p.Id == id, ct);

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        dbContext.PriceLists.AnyAsync(p => p.Id == id, ct);

    public Task<PriceItem?> GetItemAsync(Guid priceListId, Guid itemId, CancellationToken ct = default) =>
        dbContext.PriceItems.AsNoTracking()
            .SingleOrDefaultAsync(i => i.PriceListId == priceListId && i.Id == itemId, ct);

    public async Task AddAsync(PriceList priceList, CancellationToken ct = default)
    {
        dbContext.PriceLists.Add(priceList);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task AddItemAsync(PriceItem item, CancellationToken ct = default)
    {
        dbContext.PriceItems.Add(item);
        await dbContext.SaveChangesAsync(ct);
    }
}
