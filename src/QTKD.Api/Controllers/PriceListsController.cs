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

    /// <summary>Retrieves a price list and its service items.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PriceListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PriceListResponse>> GetById(Guid id, CancellationToken ct) =>
        Ok(await priceListService.GetByIdAsync(id, ct));

    /// <summary>Creates a draft price list.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PriceListResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PriceListResponse>> Create(CreatePriceListRequest request, CancellationToken ct)
    {
        var priceList = await priceListService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = priceList.Id }, priceList);
    }

    /// <summary>Lists the service items in a price list.</summary>
    [HttpGet("{id:guid}/items")]
    [ProducesResponseType(typeof(IReadOnlyList<PriceItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PriceItemResponse>>> GetItems(Guid id, CancellationToken ct) =>
        Ok(await priceListService.GetItemsAsync(id, ct));

    /// <summary>Retrieves a service item from the specified price list.</summary>
    [HttpGet("{id:guid}/items/{itemId:guid}")]
    [ProducesResponseType(typeof(PriceItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PriceItemResponse>> GetItem(Guid id, Guid itemId, CancellationToken ct) =>
        Ok(await priceListService.GetItemAsync(id, itemId, ct));

    /// <summary>Adds a service item to the specified price list.</summary>
    [HttpPost("{id:guid}/items")]
    [ProducesResponseType(typeof(PriceItemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PriceItemResponse>> AddItem(Guid id, CreatePriceItemRequest request, CancellationToken ct)
    {
        var item = await priceListService.AddItemAsync(id, request, ct);
        return CreatedAtAction(nameof(GetItem), new { id, itemId = item.Id }, item);
    }
}
