using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.Behaviors;
using PcInventory.Application.Features.Catalog.Mappers;
using PcInventory.Domain.Entities;

namespace PcInventory.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ApplicationServiceCollectionExtensions).Assembly));

        services.AddValidatorsFromAssembly(typeof(ApplicationServiceCollectionExtensions).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddTransient<ICatalogEntityMapper<Ram, DTOs.RamDto, DTOs.Requests.CreateRamRequest, DTOs.Requests.UpdateRamRequest>, RamMapper>();
        services.AddTransient<ICatalogEntityMapper<Storage, DTOs.StorageDto, DTOs.Requests.CreateStorageRequest, DTOs.Requests.UpdateStorageRequest>, StorageMapper>();
        services.AddTransient<ICatalogEntityMapper<Processor, DTOs.ProcessorDto, DTOs.Requests.CreateProcessorRequest, DTOs.Requests.UpdateProcessorRequest>, ProcessorMapper>();
        services.AddTransient<ICatalogEntityMapper<Gpu, DTOs.GpuDto, DTOs.Requests.CreateGpuRequest, DTOs.Requests.UpdateGpuRequest>, GpuMapper>();
        services.AddTransient<ICatalogEntityMapper<Psu, DTOs.PsuDto, DTOs.Requests.CreatePsuRequest, DTOs.Requests.UpdatePsuRequest>, PsuMapper>();

        return services;
    }
}
