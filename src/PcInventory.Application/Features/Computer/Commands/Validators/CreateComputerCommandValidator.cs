using FluentValidation;

namespace PcInventory.Application.Features.Computer.Commands.Validators;

public sealed class CreateComputerCommandValidator : AbstractValidator<CreateComputerCommand>
{
    public CreateComputerCommandValidator()
    {
        RuleFor(x => x.RamId).ValidComponentId();
        RuleFor(x => x.StorageId).ValidComponentId();
        RuleFor(x => x.MainBoardId).ValidComponentId();
        RuleFor(x => x.GpuId).ValidComponentId();
        RuleFor(x => x.PsuId).ValidComponentId();
        RuleFor(x => x.ProcessorId).ValidComponentId();

        RuleFor(x => x.WeightValue).ValidWeightValue();
        RuleFor(x => x.WeightUnit).ValidWeightUnit();
    }
}
