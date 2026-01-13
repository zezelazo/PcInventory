using MediatR;
using PcInventory.Application.Common;

namespace PcInventory.Application.Features.Computer.Commands;

public sealed record UpdateComputerCommand(
    Guid Id,
    Guid RamId,
    Guid StorageId,
    Guid MainBoardId,
    Guid GpuId,
    Guid PsuId,
    Guid ProcessorId,
    decimal WeightValue,
    string WeightUnit) : IRequest<Result>;
