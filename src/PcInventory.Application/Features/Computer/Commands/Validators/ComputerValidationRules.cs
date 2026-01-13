using FluentValidation;

namespace PcInventory.Application.Features.Computer.Commands.Validators;

/// <summary>
/// Shared validation rules for Computer commands.
/// </summary>
public static class ComputerValidationRules
{
    public static readonly string[] AllowedWeightUnits = ["kg", "lb", "lbs"];

    public static IRuleBuilderOptions<T, Guid> ValidComponentId<T>(this IRuleBuilder<T, Guid> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .WithMessage("Component ID is required");
    }

    public static IRuleBuilderOptions<T, decimal> ValidWeightValue<T>(this IRuleBuilder<T, decimal> ruleBuilder)
    {
        return ruleBuilder
            .GreaterThan(0)
            .WithMessage("Weight must be greater than 0");
    }

    public static IRuleBuilderOptions<T, string> ValidWeightUnit<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty()
            .WithMessage("Weight unit is required")
            .Must(u => u is not null && AllowedWeightUnits.Contains(u.ToLowerInvariant()))
            .WithMessage("Weight unit must be: kg, lb, lbs");
    }
}
