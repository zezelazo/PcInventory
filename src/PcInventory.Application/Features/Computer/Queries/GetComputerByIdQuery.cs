using MediatR;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed record GetComputerByIdQuery(Guid Id) : IRequest<Result<ComputerReadDto>>;
