using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PcInventory.API.Extensions;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Application.Features.MainBoards.Commands;
using PcInventory.Application.Features.MainBoards.Queries;
using PcInventory.Domain.Constants;

namespace PcInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MainBoardsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MainBoardsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MainBoardDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<MainBoardDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ListMainBoardsQuery(page, pageSize), cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MainBoardDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MainBoardDetailDto>> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetMainBoardByIdQuery(id), cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> Create(
        [FromBody] CreateMainBoardRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new CreateMainBoardCommand(
            request.Brand,
            request.Model,
            request.Usb2Count,
            request.Usb3Count,
            request.UsbCCount,
            request.MaxRamGb);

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
        [FromBody] UpdateMainBoardRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateMainBoardCommand(
            id,
            request.Brand,
            request.Model,
            request.Usb2Count,
            request.Usb3Count,
            request.UsbCCount,
            request.MaxRamGb);

        var result = await _mediator.Send(command, cancellationToken);
        return result.ToNoContentResult();
    }
}
