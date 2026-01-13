using Microsoft.EntityFrameworkCore;
using PcInventory.Domain.Entities;
using PcInventory.Application.ReadModels;

namespace PcInventory.Application.Abstractions.Persistence;

public interface IInventoryDbContext
{
    DbSet<Ram> Rams { get; }
    DbSet<Storage> Storages { get; }
    DbSet<MainBoard> MainBoards { get; }
    DbSet<Gpu> Gpus { get; }
    DbSet<Psu> Psus { get; }
    DbSet<Processor> Processors { get; }
    DbSet<Computer> Computers { get; }
    DbSet<User> Users { get; }

    DbSet<MainBoardSupportedCpu> MainBoardSupportedCpus { get; }
    DbSet<MainBoardSupportedGpu> MainBoardSupportedGpus { get; }
    DbSet<ComputerReadView> ComputerReadViews { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
