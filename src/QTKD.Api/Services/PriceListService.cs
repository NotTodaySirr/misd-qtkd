using QTKD.Api.DTOs;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class PriceListService(IPriceListRepository priceListRepository) : IPriceListService
{
    public async Task<IReadOnlyList<PriceListResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var priceLists = await priceListRepository.GetAllWithItemsAsync(ct);

        return priceLists
            .Select(p => new PriceListResponse(
                p.Id,
                p.Name,
                p.EffectiveDate,
                p.ExpiryDate,
                p.Status.ToString(),
                p.CreatedAt,
                p.Items
                    .OrderBy(i => i.ServiceCode)
                    .Select(i => new PriceItemResponse(
                        i.Id,
                        i.ServiceCode,
                        i.ServiceName,
                        i.Unit,
                        i.UnitPrice))
                    .ToList()))
            .ToList();
    }
}
