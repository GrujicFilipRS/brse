/**
 * Represents a unit of measurement for a specific quantity kind.
 * 
 * @typeparam TKind The type of the quantity kind associated with this unit.
 */

namespace BSRE.Physics.Units.Core;

public readonly record struct Unit<TKind>
    where TKind : IQuantityKind
{
    public string Symbol { get; }
    public float ConversionFactor { get; }
    public float Offset { get; }

    public Unit(
        string symbol,
        float conversionFactor,
        float offset = 0)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            throw new ArgumentException("Unit symbol cannot be empty.");

        if (!float.IsFinite(conversionFactor) || conversionFactor <= 0)
            throw new ArgumentOutOfRangeException(nameof(conversionFactor));

        if (!float.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(offset));

        Symbol = symbol;
        ConversionFactor = conversionFactor;
        Offset = offset;
    }

    public float ToSI(float value) =>
        value * ConversionFactor + Offset;

    public float FromSI(float value) =>
        (value - Offset) / ConversionFactor;
}