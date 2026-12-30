/**
 * Represents a unit of measurement for a specific quantity kind.
 * 
 * @typeparam TKind The type of the quantity kind associated with this unit.
 */

namespace BRSE.Physics.Units;

public readonly record struct Unit<TKind>
    where TKind : IQuantityKind
{
    public string Symbol { get; }
    public double ConversionFactor { get; }
    public double Offset { get; }

    // Unit for differences between two values, where the offset cancels out.
    // For example, 20 °C - 10 °C is 10 Δ°C, not 10 °C.
    public Unit<TKind> DifferenceUnit =>
        Offset == 0 ? this : new($"Δ{Symbol}", ConversionFactor);

    public Unit(
        string symbol,
        double conversionFactor,
        double offset = 0)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Unit symbol cannot be empty.");

        if (!double.IsFinite(conversionFactor) || conversionFactor <= 0)
            throw new ArgumentOutOfRangeException(nameof(conversionFactor));

        if (!double.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(offset));

        Symbol = symbol;
        ConversionFactor = conversionFactor;
        Offset = offset;
    }

    public double ToSI(double value) =>
        value * ConversionFactor + Offset;

    public double FromSI(double value) =>
        (value - Offset) / ConversionFactor;
}