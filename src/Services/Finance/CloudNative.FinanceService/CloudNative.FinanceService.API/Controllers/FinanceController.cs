using MediatR;
using Microsoft.AspNetCore.Mvc;
using CloudNative.FinanceService.Application.Commands.CreateFinanceItem;
using CloudNative.FinanceService.Application.Commands.DeleteFinanceItem;
using CloudNative.FinanceService.Application.Commands.UpdateFinanceItem;
using CloudNative.FinanceService.Application.DTOs;
using CloudNative.FinanceService.Application.Queries.GetFinanceItem;
using CloudNative.FinanceService.Application.Queries.GetAllFinanceItems;
using CloudNative.Core.Models;

namespace CloudNative.FinanceService.API.Controllers;

/// <summary>Finance items CRUD — Pure DDD sample: Controller talks ONLY to MediatR.</summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class FinanceController(IMediator mediator) : ControllerBase
{
    /// <summary>Get all Finance items.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<FinanceItemDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllFinanceItemsQuery(), ct);
        return Ok(ApiResponse<IReadOnlyList<FinanceItemDto>>.Ok(result));
    }

    /// <summary>Get Finance item by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FinanceItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetFinanceItemQuery(id), ct);
        return result is null
            ? NotFound(ApiResponse<FinanceItemDto>.Fail($"Item {id} not found."))
            : Ok(ApiResponse<FinanceItemDto>.Ok(result));
    }

    /// <summary>Create a new Finance item.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<FinanceItemDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateFinanceItemCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id },
            ApiResponse<FinanceItemDto>.Ok(result));
    }

    /// <summary>Update an existing Finance item.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<FinanceItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateFinanceItemCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command with { Id = id }, ct);
        return Ok(ApiResponse<FinanceItemDto>.Ok(result));
    }

    /// <summary>Delete an Finance item.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await mediator.Send(new DeleteFinanceItemCommand(id), ct);
        return NoContent();
    }
}
