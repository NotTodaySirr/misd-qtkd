using QTKD.Api.DTOs;

namespace QTKD.Api.Services;

public interface IPriceListService
{
    Task<IReadOnlyList<PriceListResponse>> GetAllAsync(CancellationToken ct = default);
    Task<PriceListResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<PriceListResponse> CreateAsync(CreatePriceListRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<PriceItemResponse>> GetItemsAsync(Guid id, CancellationToken ct = default);
    Task<PriceItemResponse> GetItemAsync(Guid id, Guid itemId, CancellationToken ct = default);
    Task<PriceItemResponse> AddItemAsync(Guid id, CreatePriceItemRequest request, CancellationToken ct = default);
}
