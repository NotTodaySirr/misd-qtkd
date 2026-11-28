using Microsoft.AspNetCore.Mvc;
using QTKD.Api.DTOs;
using QTKD.Api.Services;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public sealed class ContractsController(IContractService contractService) : ControllerBase
{
    /// <summary>
    /// Lists all contracts ordered by contract number.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ContractResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ContractResponse>>> GetAll(CancellationToken ct)
    {
        var contracts = await contractService.GetAllAsync(ct);
        return Ok(contracts);
    }

    /// <summary>
    /// Retrieves a single contract by its unique identifier.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractResponse>> GetById(Guid id, CancellationToken ct)
    {
        var contract = await contractService.GetByIdAsync(id, ct);
        return Ok(contract);
    }
}
