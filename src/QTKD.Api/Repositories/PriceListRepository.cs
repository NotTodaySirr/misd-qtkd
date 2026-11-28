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
}
