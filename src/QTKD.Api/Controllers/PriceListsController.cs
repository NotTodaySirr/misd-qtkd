using Microsoft.AspNetCore.Mvc;
using QTKD.Api.DTOs;
using QTKD.Api.Services;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/pricelists")]
public sealed class PriceListsController(IPriceListService priceListService) : ControllerBase
{
    /// <summary>
    /// Lists all price lists with their service items.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PriceListResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PriceListResponse>>> GetAll(CancellationToken ct)
    {
        var priceLists = await priceListService.GetAllAsync(ct);
        return Ok(priceLists);
    }
}
