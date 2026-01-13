using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Domain.Constants;
using PcInventory.Domain.Entities;
using PcInventory.Domain.ValueObjects;

namespace PcInventory.Infrastructure.Persistence;

public sealed class DatabaseSeeder
{
    private readonly InventoryDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMaterializedViewService _materializedViewService;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        InventoryDbContext context,
        IPasswordHasher<User> passwordHasher,
        IMaterializedViewService materializedViewService,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _materializedViewService = materializedViewService;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await _context.Users.AnyAsync(ct))
        {
            _logger.LogInformation("Database already seeded, skipping");
            return;
        }

        _logger.LogInformation("Seeding database...");

        // Wrap the transaction in the execution strategy to support retry logic
        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(ct);
            try
            {
                // 1. Seed Users
                var (adminUser, regularUser) = await SeedUsersAsync(ct);

                // 2. Seed RAMs
                var rams = await SeedRamsAsync(ct);

                // 3. Seed Storages
                var storages = await SeedStoragesAsync(ct);

                // 4. Seed PSUs
                var psus = await SeedPsusAsync(ct);

                // 5. Seed Processors
                var processors = await SeedProcessorsAsync(ct);

                // 6. Seed GPUs
                var gpus = await SeedGpusAsync(ct);

                // 7. Seed MainBoards
                var mainBoards = await SeedMainBoardsAsync(ct);

                // 8. Seed MainBoardSupportedCpus
                await SeedMainBoardSupportedCpusAsync(mainBoards, processors, ct);

                // 9. Seed MainBoardSupportedGpus
                await SeedMainBoardSupportedGpusAsync(mainBoards, gpus, ct);

                // 10. Seed Computers
                await SeedComputersAsync(adminUser, regularUser, rams, storages, psus, processors, gpus, mainBoards, ct);

                await transaction.CommitAsync(ct);
                _logger.LogInformation("Database seeded successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to seed database");
                await transaction.RollbackAsync(ct);
                throw;
            }
        });

        // 11. Refresh Materialized View (outside transaction and execution strategy)
        await _materializedViewService.RefreshComputersViewAsync(ct);
        _logger.LogInformation("Materialized view refreshed");
    }

    private async Task<(User admin, User user)> SeedUsersAsync(CancellationToken ct)
    {
        var adminUser = CreateUser("admin@pcinventory.com", "Admin123@", Roles.Admin);
        var regularUser = CreateUser("user@pcinventory.com", "User123@", Roles.User);

        _context.Users.AddRange(adminUser, regularUser);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded 2 users");
        return (adminUser, regularUser);
    }

    private User CreateUser(string email, string password, string role)
    {
        var user = new User(email, "temp-placeholder", role);
        var hash = _passwordHasher.HashPassword(user, password);
        user.SetPasswordHash(hash);
        return user;
    }

    private async Task<Dictionary<string, Ram>> SeedRamsAsync(CancellationToken ct)
    {
        var ramData = new (int capacity, string unit)[]
        {
            (8, "GB"),
            (16, "GB"),
            (32, "GB"),
            (2, "GB"),
            (512, "MB")
        };

        var rams = ramData.Select(r => new Ram(r.capacity, r.unit)).ToList();
        _context.Rams.AddRange(rams);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} RAMs", rams.Count);
        return rams.ToDictionary(r => $"{r.Capacity} {r.Unit}");
    }

    private async Task<Dictionary<string, Storage>> SeedStoragesAsync(CancellationToken ct)
    {
        var storageData = new (string type, int capacity, string unit)[]
        {
            ("SSD", 1, "TB"),
            ("HDD", 2, "TB"),
            ("HDD", 3, "TB"),
            ("HDD", 4, "TB"),
            ("SSD", 750, "GB"),
            ("SSD", 2, "TB"),
            ("SSD", 500, "GB"),
            ("SSD", 80, "GB")
        };

        var storages = storageData.Select(s => new Storage(s.type, s.capacity, s.unit)).ToList();
        _context.Storages.AddRange(storages);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} Storages", storages.Count);
        return storages.ToDictionary(s => $"{s.CapacityValue} {s.CapacityUnit} {s.Type}");
    }

    private async Task<Dictionary<int, Psu>> SeedPsusAsync(CancellationToken ct)
    {
        var wattages = new[] { 500, 450, 1000, 750, 508, 700 };

        var psus = wattages.Select(w => new Psu(w)).ToList();
        _context.Psus.AddRange(psus);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} PSUs", psus.Count);
        return psus.ToDictionary(p => p.Wattage);
    }

    private async Task<Dictionary<string, Processor>> SeedProcessorsAsync(CancellationToken ct)
    {
        var processorData = new (string brand, string model, string family, string speed)[]
        {
            ("Intel", "Celeron N3050", "Celeron", ""),
            ("AMD", "FX-4300", "FX", ""),
            ("AMD", "Athlon 5150", "Athlon", ""),
            ("AMD", "FX-8350", "FX", ""),
            ("AMD", "FX-8370", "FX", ""),
            ("Intel", "i7-6700K", "Core i7", "4GHz"),
            ("Intel", "i5-6400", "Core i5", ""),
            ("Intel", "i7 Extreme", "Core i7", "3GHz")
        };

        var processors = processorData.Select(p => new Processor(p.brand, p.model, p.family, p.speed)).ToList();
        _context.Processors.AddRange(processors);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} Processors", processors.Count);
        return processors.ToDictionary(p => p.Model);
    }

    private async Task<Dictionary<string, Gpu>> SeedGpusAsync(CancellationToken ct)
    {
        var gpuData = new (string brand, string model, int memoryGb, string family)[]
        {
            ("NVIDIA", "GeForce GTX 770", 2, "GeForce"),
            ("NVIDIA", "GeForce GTX 960", 2, "GeForce"),
            ("AMD", "Radeon R7 360", 2, "Radeon"),
            ("NVIDIA", "GeForce GTX 1080", 8, "GeForce"),
            ("AMD", "Radeon RX 480", 8, "Radeon"),
            ("AMD", "Radeon R9 380", 4, "Radeon"),
            ("AMD", "FirePro W4100", 2, "FirePro")
        };

        var gpus = gpuData.Select(g => new Gpu(g.brand, g.model, g.memoryGb, g.family)).ToList();
        _context.Gpus.AddRange(gpus);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} GPUs", gpus.Count);
        return gpus.ToDictionary(g => g.Model);
    }

    private async Task<Dictionary<string, MainBoard>> SeedMainBoardsAsync(CancellationToken ct)
    {
        var mainBoardData = new (string brand, string model, int usb2, int usb3, int usbC, int maxRamGb)[]
        {
            ("ASUS", "Prime B450M-A", 4, 2, 0, 64),
            ("Gigabyte", "B550M DS3H", 4, 3, 0, 128),
            ("MSI", "B450 TOMAHAWK", 4, 4, 0, 64),
            ("ASRock", "X370 Taichi", 5, 4, 0, 64),
            ("ASUS", "ROG STRIX Z390-E", 2, 2, 1, 128),
            ("Gigabyte", "Z490 AORUS PRO", 0, 4, 2, 128),
            ("MSI", "MEG Z490 ACE", 0, 8, 0, 128),
            ("ASUS", "Prime A320M-K", 4, 0, 0, 32),
            ("ASRock", "X299 OC Formula", 10, 10, 10, 256),
            ("Supermicro", "X11SPA-T", 4, 19, 0, 512)
        };

        var mainBoards = mainBoardData.Select(m => new MainBoard(m.brand, m.model, m.usb2, m.usb3, m.usbC, m.maxRamGb)).ToList();
        _context.MainBoards.AddRange(mainBoards);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} MainBoards", mainBoards.Count);
        return mainBoards.ToDictionary(m => m.Model);
    }

    private async Task SeedMainBoardSupportedCpusAsync(
        Dictionary<string, MainBoard> mainBoards,
        Dictionary<string, Processor> processors,
        CancellationToken ct)
    {
        var relations = new (string mainBoard, string processor)[]
        {
            ("Prime B450M-A", "Celeron N3050"),
            ("B550M DS3H", "FX-4300"),
            ("B450 TOMAHAWK", "Athlon 5150"),
            ("X370 Taichi", "FX-8350"),
            ("ROG STRIX Z390-E", "FX-8370"),
            ("Z490 AORUS PRO", "i7-6700K"),
            ("MEG Z490 ACE", "i5-6400"),
            ("Prime A320M-K", "i5-6400"),
            ("X299 OC Formula", "i7 Extreme"),
            ("X11SPA-T", "i5-6400")
        };

        var supportedCpus = relations.Select(r => new MainBoardSupportedCpu
        {
            MainBoardId = mainBoards[r.mainBoard].Id,
            ProcessorId = processors[r.processor].Id
        }).ToList();

        _context.MainBoardSupportedCpus.AddRange(supportedCpus);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} MainBoardSupportedCpus", supportedCpus.Count);
    }

    private async Task SeedMainBoardSupportedGpusAsync(
        Dictionary<string, MainBoard> mainBoards,
        Dictionary<string, Gpu> gpus,
        CancellationToken ct)
    {
        var relations = new (string mainBoard, string gpu)[]
        {
            ("Prime B450M-A", "GeForce GTX 770"),
            ("B550M DS3H", "GeForce GTX 960"),
            ("B450 TOMAHAWK", "Radeon R7 360"),
            ("X370 Taichi", "GeForce GTX 1080"),
            ("ROG STRIX Z390-E", "Radeon RX 480"),
            ("Z490 AORUS PRO", "Radeon R9 380"),
            ("MEG Z490 ACE", "GeForce GTX 1080"),
            ("Prime A320M-K", "GeForce GTX 770"),
            ("X299 OC Formula", "FirePro W4100"),
            ("X11SPA-T", "Radeon RX 480")
        };

        var supportedGpus = relations.Select(r => new MainBoardSupportedGpu
        {
            MainBoardId = mainBoards[r.mainBoard].Id,
            GpuId = gpus[r.gpu].Id
        }).ToList();

        _context.MainBoardSupportedGpus.AddRange(supportedGpus);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} MainBoardSupportedGpus", supportedGpus.Count);
    }

    private async Task SeedComputersAsync(
        User adminUser,
        User regularUser,
        Dictionary<string, Ram> rams,
        Dictionary<string, Storage> storages,
        Dictionary<int, Psu> psus,
        Dictionary<string, Processor> processors,
        Dictionary<string, Gpu> gpus,
        Dictionary<string, MainBoard> mainBoards,
        CancellationToken ct)
    {
        // Computer seed data: (owner, ram, storage, psu, processor, gpu, mainBoard, weightValue, weightUnit)
        var computerData = new (bool isAdmin, string ram, string storage, int psu, string processor, string gpu, string mainBoard, decimal weight, string weightUnit)[]
        {
            // Admin's 5 computers
            (true, "8 GB", "1 TB SSD", 500, "Celeron N3050", "GeForce GTX 770", "Prime B450M-A", 8.1m, "kg"),
            (true, "16 GB", "2 TB HDD", 500, "FX-4300", "GeForce GTX 960", "B550M DS3H", 12m, "kg"),
            (true, "8 GB", "3 TB HDD", 450, "Athlon 5150", "Radeon R7 360", "B450 TOMAHAWK", 16m, "lb"),
            (true, "16 GB", "4 TB HDD", 500, "FX-8350", "GeForce GTX 1080", "X370 Taichi", 13.8m, "lb"),
            (true, "32 GB", "750 GB SSD", 1000, "FX-8370", "Radeon RX 480", "ROG STRIX Z390-E", 7m, "kg"),

            // User's 5 computers
            (false, "32 GB", "2 TB SSD", 450, "i7-6700K", "Radeon R9 380", "Z490 AORUS PRO", 6m, "kg"),
            (false, "8 GB", "2 TB HDD", 1000, "i5-6400", "GeForce GTX 1080", "MEG Z490 ACE", 15m, "lb"),
            (false, "16 GB", "500 GB SSD", 750, "i5-6400", "GeForce GTX 770", "Prime A320M-K", 8m, "lb"),
            (false, "2 GB", "2 TB HDD", 508, "i7 Extreme", "FirePro W4100", "X299 OC Formula", 9m, "kg"),
            (false, "512 MB", "80 GB SSD", 700, "i5-6400", "Radeon RX 480", "X11SPA-T", 22m, "lb")
        };

        var computers = computerData.Select(c => new Computer(
            ramId: rams[c.ram].Id,
            storageId: storages[c.storage].Id,
            mainBoardId: mainBoards[c.mainBoard].Id,
            gpuId: gpus[c.gpu].Id,
            psuId: psus[c.psu].Id,
            processorId: processors[c.processor].Id,
            weight: new Weight(c.weight, c.weightUnit),
            createdByUserId: c.isAdmin ? adminUser.Id : regularUser.Id
        )).ToList();

        _context.Computers.AddRange(computers);
        await _context.SaveChangesAsync(ct);

        _logger.LogDebug("Seeded {Count} Computers", computers.Count);
    }
}
