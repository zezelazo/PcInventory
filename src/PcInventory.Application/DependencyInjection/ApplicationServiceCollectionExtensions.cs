using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PcInventory.Application.Abstractions.Mapping;
using PcInventory.Application.Behaviors;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Application.Features.Catalog.Handlers;
using PcInventory.Application.Features.Catalog.Mappers;
using PcInventory.Application.Features.Catalog.Queries;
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

        // Register catalog entity mappers
        services.AddTransient<ICatalogEntityMapper<Ram, RamDto, CreateRamRequest, UpdateRamRequest>, RamMapper>();
        services.AddTransient<ICatalogEntityMapper<Storage, StorageDto, CreateStorageRequest, UpdateStorageRequest>, StorageMapper>();
        services.AddTransient<ICatalogEntityMapper<Processor, ProcessorDto, CreateProcessorRequest, UpdateProcessorRequest>, ProcessorMapper>();
        services.AddTransient<ICatalogEntityMapper<Gpu, GpuDto, CreateGpuRequest, UpdateGpuRequest>, GpuMapper>();
        services.AddTransient<ICatalogEntityMapper<Psu, PsuDto, CreatePsuRequest, UpdatePsuRequest>, PsuMapper>();

        // Register generic catalog lookup handlers (MediatR doesn't auto-register open generics)
        services.AddTransient<
            IRequestHandler<GetCatalogLookupQuery<Ram, RamDto>, Result<IReadOnlyList<RamDto>>>,
            GetCatalogLookupHandler<Ram, RamDto, CreateRamRequest, UpdateRamRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogLookupQuery<Storage, StorageDto>, Result<IReadOnlyList<StorageDto>>>,
            GetCatalogLookupHandler<Storage, StorageDto, CreateStorageRequest, UpdateStorageRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogLookupQuery<Processor, ProcessorDto>, Result<IReadOnlyList<ProcessorDto>>>,
            GetCatalogLookupHandler<Processor, ProcessorDto, CreateProcessorRequest, UpdateProcessorRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogLookupQuery<Gpu, GpuDto>, Result<IReadOnlyList<GpuDto>>>,
            GetCatalogLookupHandler<Gpu, GpuDto, CreateGpuRequest, UpdateGpuRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogLookupQuery<Psu, PsuDto>, Result<IReadOnlyList<PsuDto>>>,
            GetCatalogLookupHandler<Psu, PsuDto, CreatePsuRequest, UpdatePsuRequest>>();

        // Register generic GetById handlers
        services.AddTransient<
            IRequestHandler<GetCatalogEntityByIdQuery<Ram, RamDto>, Result<RamDto>>,
            GetCatalogEntityByIdHandler<Ram, RamDto, CreateRamRequest, UpdateRamRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogEntityByIdQuery<Storage, StorageDto>, Result<StorageDto>>,
            GetCatalogEntityByIdHandler<Storage, StorageDto, CreateStorageRequest, UpdateStorageRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogEntityByIdQuery<Processor, ProcessorDto>, Result<ProcessorDto>>,
            GetCatalogEntityByIdHandler<Processor, ProcessorDto, CreateProcessorRequest, UpdateProcessorRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogEntityByIdQuery<Gpu, GpuDto>, Result<GpuDto>>,
            GetCatalogEntityByIdHandler<Gpu, GpuDto, CreateGpuRequest, UpdateGpuRequest>>();

        services.AddTransient<
            IRequestHandler<GetCatalogEntityByIdQuery<Psu, PsuDto>, Result<PsuDto>>,
            GetCatalogEntityByIdHandler<Psu, PsuDto, CreatePsuRequest, UpdatePsuRequest>>();

        // Register generic List handlers
        services.AddTransient<
            IRequestHandler<ListCatalogEntitiesQuery<Ram, RamDto>, Result<PagedResult<RamDto>>>,
            ListCatalogEntitiesHandler<Ram, RamDto, CreateRamRequest, UpdateRamRequest>>();

        services.AddTransient<
            IRequestHandler<ListCatalogEntitiesQuery<Storage, StorageDto>, Result<PagedResult<StorageDto>>>,
            ListCatalogEntitiesHandler<Storage, StorageDto, CreateStorageRequest, UpdateStorageRequest>>();

        services.AddTransient<
            IRequestHandler<ListCatalogEntitiesQuery<Processor, ProcessorDto>, Result<PagedResult<ProcessorDto>>>,
            ListCatalogEntitiesHandler<Processor, ProcessorDto, CreateProcessorRequest, UpdateProcessorRequest>>();

        services.AddTransient<
            IRequestHandler<ListCatalogEntitiesQuery<Gpu, GpuDto>, Result<PagedResult<GpuDto>>>,
            ListCatalogEntitiesHandler<Gpu, GpuDto, CreateGpuRequest, UpdateGpuRequest>>();

        services.AddTransient<
            IRequestHandler<ListCatalogEntitiesQuery<Psu, PsuDto>, Result<PagedResult<PsuDto>>>,
            ListCatalogEntitiesHandler<Psu, PsuDto, CreatePsuRequest, UpdatePsuRequest>>();

        return services;
    }
}
