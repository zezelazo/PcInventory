using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;
using PcInventory.Application.Events;
using PcInventory.Domain.ValueObjects;
using ComputerEntity = PcInventory.Domain.Entities.Computer;

namespace PcInventory.Application.Features.Computer.Commands;

public sealed class CreateComputerHandler : IRequestHandler<CreateComputerCommand, Result<Guid>>
{
    private readonly IInventoryDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<CreateComputerHandler> _logger;

    public CreateComputerHandler(
        IInventoryDbContext db,
        ICurrentUserService currentUser,
        ILogger<CreateComputerHandler> logger)
    {
        _db = db;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<Result<Guid>> Handle(CreateComputerCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            return Result<Guid>.Unauthorized("User not authenticated");

        var userId = _currentUser.UserId.Value;

        _logger.LogInformation("Creating computer for user {UserId}", userId);

        // Validate that all components exist before creating the computer
        var validationResult = await ValidateComponentsExistAsync(request, cancellationToken);
        if (!validationResult.IsSuccess)
        {
            _logger.LogWarning("Component validation failed: {Error}", validationResult.Error);
            return Result<Guid>.ValidationError(validationResult.Error!);
        }

        var computer = new ComputerEntity(
            request.RamId,
            request.StorageId,
            request.MainBoardId,
            request.GpuId,
            request.PsuId,
            request.ProcessorId,
            new Weight(request.WeightValue, request.WeightUnit),
            userId);

        computer.AddDomainEvent(new ComputerChangedEvent(computer.Id, ChangeType.Created));

        _db.Computers.Add(computer);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Computer {ComputerId} created successfully for user {UserId}", computer.Id, userId);

        return Result<Guid>.Success(computer.Id);
    }

    private async Task<Result> ValidateComponentsExistAsync(CreateComputerCommand request, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        var ramExists = await _db.Rams.AnyAsync(r => r.Id == request.RamId, cancellationToken);
        if (!ramExists)
            errors.Add($"RAM with ID '{request.RamId}' does not exist");

        var storageExists = await _db.Storages.AnyAsync(s => s.Id == request.StorageId, cancellationToken);
        if (!storageExists)
            errors.Add($"Storage with ID '{request.StorageId}' does not exist");

        var mainBoardExists = await _db.MainBoards.AnyAsync(m => m.Id == request.MainBoardId, cancellationToken);
        if (!mainBoardExists)
            errors.Add($"MainBoard with ID '{request.MainBoardId}' does not exist");

        var gpuExists = await _db.Gpus.AnyAsync(g => g.Id == request.GpuId, cancellationToken);
        if (!gpuExists)
            errors.Add($"GPU with ID '{request.GpuId}' does not exist");

        var psuExists = await _db.Psus.AnyAsync(p => p.Id == request.PsuId, cancellationToken);
        if (!psuExists)
            errors.Add($"PSU with ID '{request.PsuId}' does not exist");

        var processorExists = await _db.Processors.AnyAsync(p => p.Id == request.ProcessorId, cancellationToken);
        if (!processorExists)
            errors.Add($"Processor with ID '{request.ProcessorId}' does not exist");

        if (errors.Count > 0)
            return Result.ValidationError(string.Join("; ", errors));

        return Result.Success();
    }
}
