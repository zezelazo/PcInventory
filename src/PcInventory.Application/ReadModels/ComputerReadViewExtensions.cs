using PcInventory.Application.DTOs;

namespace PcInventory.Application.ReadModels;

public static class ComputerReadViewExtensions
{
    public static ComputerReadDto ToDto(this ComputerReadView view)
    {
        return new ComputerReadDto
        {
            Id = view.Id,
            CreatedByUserId = view.CreatedByUserId,
            CreatedAt = view.CreatedAt,
            CreatedBy = view.CreatedBy,
            // Component IDs
            RamId = view.RamId,
            StorageId = view.StorageId,
            ProcessorId = view.ProcessorId,
            GpuId = view.GpuId,
            MainBoardId = view.MainBoardId,
            PsuId = view.PsuId,
            WeightValue = view.WeightValue,
            WeightUnit = view.WeightUnit,
            // Descriptions
            RamDescription = view.RamDescription,
            StorageDescription = view.StorageDescription,
            ProcessorDescription = view.ProcessorDescription,
            GpuDescription = view.GpuDescription,
            MainBoardPorts = view.MainBoardPorts,
            MainBoardDescription = view.MainBoardDescription,
            PsuDescription = view.PsuDescription,
            WeightDescription = view.WeightDescription
        };
    }

    public static IQueryable<ComputerReadDto> ToDto(this IQueryable<ComputerReadView> query)
    {
        return query.Select(v => new ComputerReadDto
        {
            Id = v.Id,
            CreatedByUserId = v.CreatedByUserId,
            CreatedAt = v.CreatedAt,
            CreatedBy = v.CreatedBy,
            // Component IDs
            RamId = v.RamId,
            StorageId = v.StorageId,
            ProcessorId = v.ProcessorId,
            GpuId = v.GpuId,
            MainBoardId = v.MainBoardId,
            PsuId = v.PsuId,
            WeightValue = v.WeightValue,
            WeightUnit = v.WeightUnit,
            // Descriptions
            RamDescription = v.RamDescription,
            StorageDescription = v.StorageDescription,
            ProcessorDescription = v.ProcessorDescription,
            GpuDescription = v.GpuDescription,
            MainBoardPorts = v.MainBoardPorts,
            MainBoardDescription = v.MainBoardDescription,
            PsuDescription = v.PsuDescription,
            WeightDescription = v.WeightDescription
        });
    }
}
