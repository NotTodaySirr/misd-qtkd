using QTKD.Api.DTOs;

namespace QTKD.Api.Services;

public interface IPriceListService
{
    Task<IReadOnlyList<PriceListResponse>> GetAllAsync(CancellationToken ct = default);
}
