using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PcInventory.API.Tests.Infrastructure;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Domain.Constants;
using PcInventory.Domain.Entities;
using PcInventory.Domain.ValueObjects;
using PcInventory.Infrastructure.Persistence;

namespace PcInventory.API.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    public TestSeedData Seed { get; private set; } = default!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Replace authentication with test scheme
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                options.DefaultChallengeScheme = TestAuthHandler.Scheme;
            }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.Scheme, _ => { });

            // Replace database with in-memory
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<InventoryDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<InventoryDbContext>(options => options.UseInMemoryDatabase("ApiTests"));
            services.AddScoped<IInventoryDbContext>(sp => sp.GetRequiredService<InventoryDbContext>());

            // Build provider and seed data
            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
            db.Database.EnsureCreated();
            Seed = SeedDatabase(db);
        });
    }

    private static TestSeedData SeedDatabase(InventoryDbContext db)
    {
        db.Users.RemoveRange(db.Users);
        db.Rams.RemoveRange(db.Rams);
        db.Gpus.RemoveRange(db.Gpus);
        db.Storages.RemoveRange(db.Storages);
        db.Processors.RemoveRange(db.Processors);
        db.Psus.RemoveRange(db.Psus);
        db.MainBoards.RemoveRange(db.MainBoards);
        db.Computers.RemoveRange(db.Computers);
        db.SaveChanges();

        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();

        var adminUser = new User("admin@test.com", string.Empty, Roles.Admin);
        adminUser.SetPasswordHash(hasher.HashPassword(adminUser, "Admin123$"));
        db.Users.Add(adminUser);
        db.SaveChanges();

        TestAuthHandler.DefaultUserId = adminUser.Id;

        var ram = new Ram(16, "GB");
        var storage = new Storage("SSD", 512, "GB");
        var mainBoard = new MainBoard("MSI", "B550", 4, 2, 1, 64);
        var gpu = new Gpu("NVIDIA", "RTX 3060", 12, "Ampere");
        var psu = new Psu(650);
        var processor = new Processor("AMD", "Ryzen 5600X", "Ryzen", "3.7GHz");

        db.AddRange(ram, storage, mainBoard, gpu, psu, processor);
        db.SaveChanges();

        var computer = new Computer(
            ram.Id,
            storage.Id,
            mainBoard.Id,
            gpu.Id,
            psu.Id,
            processor.Id,
            new Weight(2.5m, "kg"),
            adminUser.Id);

        db.Computers.Add(computer);

        var loginUser = new User("user@test.com", string.Empty, Roles.User);
        loginUser.SetPasswordHash(hasher.HashPassword(loginUser, "User123$"));
        db.Users.Add(loginUser);

        db.SaveChanges();

        return new TestSeedData(
            AdminUserId: adminUser.Id,
            AdminEmail: adminUser.Email,
            AdminPassword: "Admin123$",
            RegularUserEmail: loginUser.Email,
            RegularUserPassword: "User123$",
            RamId: ram.Id,
            StorageId: storage.Id,
            MainBoardId: mainBoard.Id,
            GpuId: gpu.Id,
            PsuId: psu.Id,
            ProcessorId: processor.Id,
            ComputerId: computer.Id);
    }
}

public sealed record TestSeedData(
    Guid AdminUserId,
    string AdminEmail,
    string AdminPassword,
    string RegularUserEmail,
    string RegularUserPassword,
    Guid RamId,
    Guid StorageId,
    Guid MainBoardId,
    Guid GpuId,
    Guid PsuId,
    Guid ProcessorId,
    Guid ComputerId);
