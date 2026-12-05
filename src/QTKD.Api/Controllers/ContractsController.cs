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

    /// <summary>Creates a draft contract for an active customer.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ContractResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContractResponse>> Create(SaveContractRequest request, CancellationToken ct)
    {
        var contract = await contractService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = contract.Id }, contract);
    }

    /// <summary>Replaces editable contract details and saves the contract as Draft (CTR-01).</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContractResponse>> Update(Guid id, SaveContractRequest request, CancellationToken ct) =>
        Ok(await contractService.UpdateAsync(id, request, ct));

    /// <summary>Submits a complete draft and moves it to PendingApproval (US03, CTR-02, CTR-03).</summary>
    [HttpPost("{id:guid}/submit")]
    [ProducesResponseType(typeof(ContractResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ContractResponse>> Submit(Guid id, CancellationToken ct) =>
        Ok(await contractService.SubmitAsync(id, ct));
}
