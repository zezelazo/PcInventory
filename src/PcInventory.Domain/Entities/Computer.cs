using PcInventory.Domain.Common;
using PcInventory.Domain.ValueObjects;

namespace PcInventory.Domain.Entities;

public class Computer : BaseEntity
{
    public Guid RamId { get; private set; }
    public Ram? Ram { get; private set; }

    public Guid StorageId { get; private set; }
    public Storage? Storage { get; private set; }

    public Guid MainBoardId { get; private set; }
    public MainBoard? MainBoard { get; private set; }

    public Guid GpuId { get; private set; }
    public Gpu? Gpu { get; private set; }

    public Guid PsuId { get; private set; }
    public Psu? Psu { get; private set; }

    public Guid ProcessorId { get; private set; }
    public Processor? Processor { get; private set; }

    public Guid CreatedByUserId { get; private set; }
    public User? CreatedByUser { get; private set; }

    public decimal WeightKg { get; private set; }
    public string WeightUnit { get; private set; } = "kg";

    private Computer() { }

    public Computer(
        Guid ramId,
        Guid storageId,
        Guid mainBoardId,
        Guid gpuId,
        Guid psuId,
        Guid processorId,
        Weight weight,
        Guid createdByUserId)
    {
        SetOwner(createdByUserId);
        UpdateComponents(ramId, storageId, mainBoardId, gpuId, psuId, processorId);
        UpdateWeight(weight);
    }

    public void UpdateComponents(
        Guid ramId,
        Guid storageId,
        Guid mainBoardId,
        Guid gpuId,
        Guid psuId,
        Guid processorId)
    {
        if (ramId == Guid.Empty) throw new ArgumentException("RamId is required", nameof(ramId));
        if (storageId == Guid.Empty) throw new ArgumentException("StorageId is required", nameof(storageId));
        if (mainBoardId == Guid.Empty) throw new ArgumentException("MainBoardId is required", nameof(mainBoardId));
        if (gpuId == Guid.Empty) throw new ArgumentException("GpuId is required", nameof(gpuId));
        if (psuId == Guid.Empty) throw new ArgumentException("PsuId is required", nameof(psuId));
        if (processorId == Guid.Empty) throw new ArgumentException("ProcessorId is required", nameof(processorId));

        RamId = ramId;
        StorageId = storageId;
        MainBoardId = mainBoardId;
        GpuId = gpuId;
        PsuId = psuId;
        ProcessorId = processorId;
    }

    public void UpdateWeight(Weight weight)
    {
        WeightKg = weight.ToKilograms();
        WeightUnit = weight.Unit;
    }

    public void SetOwner(Guid userId)
    {
        if (userId == Guid.Empty) throw new ArgumentException("CreatedByUserId is required", nameof(userId));
        CreatedByUserId = userId;
    }
}
