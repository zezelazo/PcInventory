using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcInventory.API.Extensions;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Application.Features.Catalog.Commands;
using PcInventory.Application.Features.Catalog.Queries;
using PcInventory.Domain.Constants;
using PcInventory.Domain.Entities;

namespace PcInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RamsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RamsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<RamDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<RamDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new ListCatalogEntitiesQuery<Ram, RamDto>(page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RamDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RamDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogEntityByIdQuery<Ram, RamDto>(id);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreateRamRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateCatalogEntityCommand<Ram, CreateRamRequest>(request);
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToCreatedResult(nameof(GetById), id => new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateRamRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateCatalogEntityCommand<Ram, UpdateRamRequest>(id, request);
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToNoContentResult();
    }
}

public sealed record CreateRamRequest(int Capacity, string Unit);
public sealed record UpdateRamRequest(int Capacity, string Unit);
