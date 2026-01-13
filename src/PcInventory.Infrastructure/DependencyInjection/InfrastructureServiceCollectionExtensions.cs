using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PcInventory.Application.Abstractions.Caching;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Domain.Entities;
using PcInventory.Infrastructure.Caching;
using PcInventory.Infrastructure.Interceptors;
using PcInventory.Infrastructure.Options;
using PcInventory.Infrastructure.Persistence;
using PcInventory.Infrastructure.Persistence.Repositories;
using PcInventory.Infrastructure.Services;

namespace PcInventory.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddMemoryCache();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        // Only configure Npgsql if we have a connection string (not in testing)
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddScoped<AuditSaveChangesInterceptor>();

            services.AddDbContext<InventoryDbContext>((sp, options) =>
            {
                options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure());
                
                var interceptor = sp.GetService<AuditSaveChangesInterceptor>();
                if (interceptor != null)
                {
                    options.AddInterceptors(interceptor);
                }
            });

            services.AddScoped<IInventoryDbContext>(sp => sp.GetRequiredService<InventoryDbContext>());
        }

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        services.AddSingleton<ICatalogCacheService, CatalogCacheService>();
        services.AddScoped<IMaterializedViewService, MaterializedViewService>();

        services.AddScoped<ICatalogRepository<Ram>, CatalogRepository<Ram>>();
        services.AddScoped<ICatalogRepository<Storage>, CatalogRepository<Storage>>();
        services.AddScoped<ICatalogRepository<Processor>, CatalogRepository<Processor>>();
        services.AddScoped<ICatalogRepository<Gpu>, CatalogRepository<Gpu>>();
        services.AddScoped<ICatalogRepository<Psu>, CatalogRepository<Psu>>();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddSingleton<IPasswordValidator, PasswordValidator>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
