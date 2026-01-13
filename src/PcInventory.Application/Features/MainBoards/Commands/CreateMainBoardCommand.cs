using MediatR;
using PcInventory.Application.Common;

namespace PcInventory.Application.Features.MainBoards.Commands;

public sealed record CreateMainBoardCommand(
    string Brand,
    string Model,
    int Usb2Count,
    int Usb3Count,
    int UsbCCount,
    int MaxRamGb) : IRequest<Result<Guid>>;
