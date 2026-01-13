namespace PcInventory.Domain.ValueObjects;

public readonly record struct Weight
{
    public decimal Value { get; init; }
    public string Unit { get; init; }

    public Weight(decimal value, string unit)
    {
        if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value));
        if (string.IsNullOrWhiteSpace(unit)) throw new ArgumentException("Unit is required", nameof(unit));

        Value = value;
        Unit = unit;
    }

    public decimal ToKilograms()
        => Unit.ToLowerInvariant() switch
        {
            "kg" => Value,
            "lb" or "lbs" => Math.Round(Value * 0.45359237m, 3),
            _ => throw new InvalidOperationException("Unsupported weight unit. Use: kg, lb, lbs")
        };
}
