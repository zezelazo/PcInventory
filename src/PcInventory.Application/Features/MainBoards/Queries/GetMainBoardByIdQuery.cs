using MediatR;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.MainBoards.Queries;

public sealed record GetMainBoardByIdQuery(Guid Id) : IRequest<Result<MainBoardDetailDto>>;
