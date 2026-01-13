using MediatR;
using PcInventory.Application.Common;

namespace PcInventory.Application.Features.MainBoards.Commands;

public sealed record UpdateMainBoardCommand(
    Guid Id,
    string Brand,
    string Model,
    int Usb2Count,
    int Usb3Count,
    int UsbCCount,
    int MaxRamGb) : IRequest<Result>;
