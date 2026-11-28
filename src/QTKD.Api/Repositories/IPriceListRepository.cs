using QTKD.Api.Entities;

namespace QTKD.Api.Repositories;

public interface IPriceListRepository
{
    Task<IReadOnlyList<PriceList>> GetAllWithItemsAsync(CancellationToken ct = default);
}
