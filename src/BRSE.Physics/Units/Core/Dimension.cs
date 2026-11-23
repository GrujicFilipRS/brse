/**
 * Represents the physical dimensions of a quantity in terms of the seven base SI units.
 * Each property corresponds to the exponent of the respective base unit in the dimensional analysis.
 */

namespace BSRE.Physics.Units.Core;

public readonly record struct Dimension(
    int Length,
    int Mass,
    int Time,
    int Current,
    int Temperature,
    int Amount,
    int LuminousIntensity
)
{
    public static readonly Dimension Dimensionless =
        new(0, 0, 0, 0, 0, 0, 0);

    public static readonly Dimension LengthDimension =
        new(1, 0, 0, 0, 0, 0, 0);

    public static readonly Dimension MassDimension =
        new(0, 1, 0, 0, 0, 0, 0);

    public static readonly Dimension TimeDimension =
        new(0, 0, 1, 0, 0, 0, 0);

    public static readonly Dimension TemperatureDimension =
        new(0, 0, 0, 0, 1, 0, 0);

    public static Dimension operator +(Dimension a, Dimension b) =>
        new(
            a.Length + b.Length,
            a.Mass + b.Mass,
            a.Time + b.Time,
            a.Current + b.Current,
            a.Temperature + b.Temperature,
            a.Amount + b.Amount,
            a.LuminousIntensity + b.LuminousIntensity
        );

    public static Dimension operator -(Dimension a, Dimension b) =>
        new(
            a.Length - b.Length,
            a.Mass - b.Mass,
            a.Time - b.Time,
            a.Current - b.Current,
            a.Temperature - b.Temperature,
            a.Amount - b.Amount,
            a.LuminousIntensity - b.LuminousIntensity
        );

    public static Dimension operator *(Dimension a, int exponent) =>
        new(
            a.Length * exponent,
            a.Mass * exponent,
            a.Time * exponent,
            a.Current * exponent,
            a.Temperature * exponent,
            a.Amount * exponent,
            a.LuminousIntensity * exponent
        );

    public override string ToString() =>
        $"[{Length}, {Mass}, {Time}, {Current}, " +
        $"{Temperature}, {Amount}, {LuminousIntensity}]";
}