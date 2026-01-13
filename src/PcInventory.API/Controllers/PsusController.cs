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
public class PsusController : ControllerBase
{
    private readonly IMediator _mediator;

    public PsusController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PsuDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PsuDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var query = new ListCatalogEntitiesQuery<Psu, PsuDto>(page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PsuDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PsuDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var query = new GetCatalogEntityByIdQuery<Psu, PsuDto>(id);
        var result = await _mediator.Send(query, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreatePsuRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateCatalogEntityCommand<Psu, CreatePsuRequest>(request);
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
        [FromBody] UpdatePsuRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateCatalogEntityCommand<Psu, UpdatePsuRequest>(id, request);
        var result = await _mediator.Send(command, cancellationToken);
        return result.ToNoContentResult();
    }
}
