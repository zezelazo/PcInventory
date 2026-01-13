using MediatR;
using PcInventory.Application.Abstractions.Services;

namespace PcInventory.Application.Events.Handlers;

public sealed class ComputerChangedHandler : INotificationHandler<ComputerChangedEvent>
{
    private readonly IMaterializedViewService _viewService;

    public ComputerChangedHandler(IMaterializedViewService viewService)
    {
        _viewService = viewService;
    }

    public async Task Handle(ComputerChangedEvent notification, CancellationToken cancellationToken)
    {
        await _viewService.RefreshComputersViewAsync(cancellationToken);
    }
}
