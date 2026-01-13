using MediatR;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.MainBoards.Queries;

public sealed record ListMainBoardsQuery(int Page = 1, int PageSize = 50) : IRequest<Result<PagedResult<MainBoardDto>>>;
