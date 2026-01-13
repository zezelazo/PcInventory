using MediatR;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed record SearchComputersQuery(
    string? Cursor = null,
    int PageSize = 20,
    string? ProcessorFilter = null,
    string? GpuFilter = null,
    int? MinRamCapacity = null,
    string? RamUnit = null) : IRequest<Result<CursorPagedResult<ComputerReadDto>>>;
