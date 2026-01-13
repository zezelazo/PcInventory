using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Domain.Entities;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.ReadModels;
using PcInventory.Domain.Common;

namespace PcInventory.Infrastructure.Persistence;

public sealed class InventoryDbContext : DbContext, IInventoryDbContext
{
    private readonly IMediator _mediator;

    public InventoryDbContext(DbContextOptions<InventoryDbContext> options, IMediator mediator)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<Ram> Rams => Set<Ram>();
    public DbSet<Storage> Storages => Set<Storage>();
    public DbSet<MainBoard> MainBoards => Set<MainBoard>();
    public DbSet<Gpu> Gpus => Set<Gpu>();
    public DbSet<Psu> Psus => Set<Psu>();
    public DbSet<Processor> Processors => Set<Processor>();
    public DbSet<Computer> Computers => Set<Computer>();
    public DbSet<User> Users => Set<User>();

    public DbSet<MainBoardSupportedCpu> MainBoardSupportedCpus => Set<MainBoardSupportedCpu>();
    public DbSet<MainBoardSupportedGpu> MainBoardSupportedGpus => Set<MainBoardSupportedGpu>();
    public DbSet<ComputerReadView> ComputerReadViews => Set<ComputerReadView>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEvents = GetDomainEvents();

        var result = await base.SaveChangesAsync(cancellationToken);

        await DispatchDomainEventsAsync(domainEvents, cancellationToken);

        return result;
    }

    private List<IDomainEvent> GetDomainEvents()
    {
        var entities = ChangeTracker
            .Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = entities
            .SelectMany(e => e.DomainEvents)
            .ToList();

        foreach (var entity in entities)
        {
            entity.ClearDomainEvents();
        }

        return domainEvents;
    }

    private async Task DispatchDomainEventsAsync(List<IDomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            await _mediator.Publish(domainEvent, cancellationToken);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);

        modelBuilder.Entity<MainBoardSupportedCpu>()
            .HasKey(x => new { x.MainBoardId, x.ProcessorId });

        modelBuilder.Entity<MainBoardSupportedGpu>()
            .HasKey(x => new { x.MainBoardId, x.GpuId });

        base.OnModelCreating(modelBuilder);
    }
}
