using MediatR;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed record ComputerGridQuery(
    int Page = 1,
    int PageSize = 50,
    string? SortField = null,
    string SortDirection = "desc",
    IReadOnlyList<GridFilter>? Filters = null) : IRequest<Result<PagedResult<ComputerReadDto>>>;
