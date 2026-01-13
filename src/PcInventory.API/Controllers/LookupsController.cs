using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcInventory.API.Extensions;
using PcInventory.Application.DTOs;
using PcInventory.Application.Features.Catalog.Queries;
using PcInventory.Application.Features.MainBoards.Queries;
using PcInventory.Domain.Entities;

namespace PcInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LookupsController : ControllerBase
{
    private readonly IMediator _mediator;

    public LookupsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("gpus")]
    [ProducesResponseType(typeof(IReadOnlyList<GpuDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<GpuDto>>> GetGpus(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogLookupQuery<Gpu, GpuDto>(take);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("processors")]
    [ProducesResponseType(typeof(IReadOnlyList<ProcessorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProcessorDto>>> GetProcessors(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogLookupQuery<Processor, ProcessorDto>(take);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("mainboards")]
    [ProducesResponseType(typeof(IReadOnlyList<MainBoardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MainBoardDto>>> GetMainBoards(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new ListMainBoardsQuery(1, take);
        var result = await _mediator.Send(query, cancellationToken);
        if (!result.IsSuccess)
            return NotFound(result.Error);
        return Ok(result.Value!.Items);
    }

    [HttpGet("storages")]
    [ProducesResponseType(typeof(IReadOnlyList<StorageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StorageDto>>> GetStorages(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogLookupQuery<Storage, StorageDto>(take);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("psus")]
    [ProducesResponseType(typeof(IReadOnlyList<PsuDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PsuDto>>> GetPsus(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogLookupQuery<Psu, PsuDto>(take);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("rams")]
    [ProducesResponseType(typeof(IReadOnlyList<RamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RamDto>>> GetRams(
        [FromQuery] int take = 200,
        CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogLookupQuery<Ram, RamDto>(take);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }
}
