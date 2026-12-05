using QTKD.Api.DTOs;
using QTKD.Api.Entities;
using QTKD.Api.Exceptions;
using QTKD.Api.Repositories;

namespace QTKD.Api.Services;

public sealed class PriceListService(IPriceListRepository priceListRepository) : IPriceListService
{
    public async Task<IReadOnlyList<PriceListResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var priceLists = await priceListRepository.GetAllWithItemsAsync(ct);

        return priceLists.Select(MapToResponse).ToList();
    }

    public async Task<PriceListResponse> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        MapToResponse(await GetPriceListAsync(id, ct));

    public async Task<PriceListResponse> CreateAsync(CreatePriceListRequest request, CancellationToken ct = default)
    {
        var effectiveDate = request.EffectiveDate
            ?? throw new DomainValidationException("effectiveDate", "Effective date is required.");
        if (request.ExpiryDate < effectiveDate)
        {
            throw new DomainValidationException("expiryDate", "Expiry date must be on or after effective date.");
        }

        var priceList = new PriceList
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            EffectiveDate = effectiveDate,
            ExpiryDate = request.ExpiryDate,
            Status = PriceListStatus.Draft
        };
        await priceListRepository.AddAsync(priceList, ct);
        return MapToResponse(priceList);
    }

    public async Task<IReadOnlyList<PriceItemResponse>> GetItemsAsync(Guid id, CancellationToken ct = default) =>
        MapItems(await GetPriceListAsync(id, ct));

    public async Task<PriceItemResponse> GetItemAsync(Guid id, Guid itemId, CancellationToken ct = default)
    {
        var item = await priceListRepository.GetItemAsync(id, itemId, ct)
            ?? throw new EntityNotFoundException("PriceItem", itemId);
        return MapItem(item);
    }

    public async Task<PriceItemResponse> AddItemAsync(Guid id, CreatePriceItemRequest request, CancellationToken ct = default)
    {
        if (!await priceListRepository.ExistsAsync(id, ct))
        {
            throw new EntityNotFoundException("PriceList", id);
        }
        if (request.UnitPrice <= 0 || request.UnitPrice > 9999999999999999.99m ||
            decimal.Round(request.UnitPrice, 2) != request.UnitPrice)
        {
            throw new DomainValidationException("unitPrice", "Unit price must be positive and fit numeric(18,2).");
        }

        var item = new PriceItem
        {
            Id = Guid.NewGuid(),
            PriceListId = id,
            ServiceCode = request.ServiceCode.Trim(),
            ServiceName = request.ServiceName?.Trim(),
            Unit = request.Unit?.Trim(),
            UnitPrice = request.UnitPrice
        };
        await priceListRepository.AddItemAsync(item, ct);
        return MapItem(item);
    }

    private async Task<PriceList> GetPriceListAsync(Guid id, CancellationToken ct) =>
        await priceListRepository.GetByIdWithItemsAsync(id, ct)
            ?? throw new EntityNotFoundException("PriceList", id);

    private static PriceListResponse MapToResponse(PriceList priceList) =>
        new(priceList.Id, priceList.Name, priceList.EffectiveDate, priceList.ExpiryDate,
            priceList.Status.ToString(), priceList.CreatedAt, MapItems(priceList));

    private static IReadOnlyList<PriceItemResponse> MapItems(PriceList priceList) =>
        priceList.Items.OrderBy(i => i.ServiceCode).Select(MapItem).ToList();

    private static PriceItemResponse MapItem(PriceItem item) =>
        new(item.Id, item.ServiceCode, item.ServiceName, item.Unit, item.UnitPrice);
}
