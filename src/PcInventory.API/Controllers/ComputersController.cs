using System.Text.Json;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcInventory.API.Extensions;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Application.Features.Computer.Commands;
using PcInventory.Application.Features.Computer.Queries;

namespace PcInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComputersController : ControllerBase
{
    private readonly IMediator _mediator;

    public ComputersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CursorPagedResult<ComputerReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<CursorPagedResult<ComputerReadDto>>> Search(
        [FromQuery] string? cursor = null,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? processorFilter = null,
        [FromQuery] string? gpuFilter = null,
        [FromQuery] int? minRamCapacity = null,
        [FromQuery] string? ramUnit = null,
        CancellationToken cancellationToken = default)
    {
        var query = new SearchComputersQuery(cursor, pageSize, processorFilter, gpuFilter, minRamCapacity, ramUnit);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("grid")]
    [ProducesResponseType(typeof(PagedResult<ComputerReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ComputerReadDto>>> GetGrid(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? sortField = null,
        [FromQuery] string sortDirection = "desc",
        [FromQuery] string? filters = null,
        CancellationToken cancellationToken = default)
    {
        var filterList = string.IsNullOrWhiteSpace(filters)
            ? null
            : JsonSerializer.Deserialize<List<GridFilter>>(filters);

        var query = new ComputerGridQuery(page, pageSize, sortField, sortDirection, filterList);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ComputerReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComputerReadDto>> GetById(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var query = new GetComputerByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreateComputerRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateComputerCommand(
            request.RamId,
            request.StorageId,
            request.MainBoardId,
            request.GpuId,
            request.PsuId,
            request.ProcessorId,
            request.WeightValue,
            request.WeightUnit);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToCreatedResult(nameof(GetById), id => new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "ComputerOwnerOrAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateComputerRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateComputerCommand(
            id,
            request.RamId,
            request.StorageId,
            request.MainBoardId,
            request.GpuId,
            request.PsuId,
            request.ProcessorId,
            request.WeightValue,
            request.WeightUnit);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToNoContentResult();
    }
}

public sealed record CreateComputerRequest(
    Guid RamId,
    Guid StorageId,
    Guid MainBoardId,
    Guid GpuId,
    Guid PsuId,
    Guid ProcessorId,
    decimal WeightValue,
    string WeightUnit);

public sealed record UpdateComputerRequest(
    Guid RamId,
    Guid StorageId,
    Guid MainBoardId,
    Guid GpuId,
    Guid PsuId,
    Guid ProcessorId,
    decimal WeightValue,
    string WeightUnit);
