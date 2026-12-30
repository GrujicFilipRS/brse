/**
 * Represents a physical quantity with a specific unit of measurement.
 * The quantity is always stored in SI base units, but can be expressed in any unit of the same kind.
 * 
 * @typeparam TKind The kind of quantity (e.g., Length, Mass, Time).
 */

namespace BRSE.Physics.Units;

public readonly record struct Quantity<TKind>
    where TKind : IQuantityKind
{
    // Always stored in SI base units.
    public double SIValue { get; }

    // Preferred display unit.
    public Unit<TKind> Unit { get; }

    // Value expressed in the selected unit.
    public double Value => Unit.FromSI(SIValue);

    public Quantity(double value, Unit<TKind> unit)
    {
        Unit = unit;
        SIValue = unit.ToSI(value);
    }

    private Quantity(double siValue, Unit<TKind> unit, bool isSI)
    {
        SIValue = siValue;
        Unit = unit;
    }

    public static Quantity<TKind> FromSI(
        double siValue,
        Unit<TKind> displayUnit)
    {
        return new Quantity<TKind>(
            siValue,
            displayUnit,
            true
        );
    }

    public Quantity<TKind> ToUnit(Unit<TKind> targetUnit)
    {
        return FromSI(SIValue, targetUnit);
    }

    public static Quantity<TKind> operator +(
        Quantity<TKind> a,
        Quantity<TKind> b)
    {
        // Adding a difference to an offset value (Δ°C + °C) gives an offset value.
        Unit<TKind> unit = a.Unit.Offset == 0 && b.Unit.Offset != 0
            ? b.Unit
            : a.Unit;

        return FromSI(
            a.SIValue + b.SIValue,
            unit
        );
    }

    public static Quantity<TKind> operator -(
        Quantity<TKind> a,
        Quantity<TKind> b)
    {
        // Subtracting two offset values (°C - °C) cancels the offset.
        Unit<TKind> unit = b.Unit.Offset == 0
            ? a.Unit
            : a.Unit.DifferenceUnit;

        return FromSI(
            a.SIValue - b.SIValue,
            unit
        );
    }

    public static Quantity<TKind> operator -(Quantity<TKind> quantity)
    {
        return FromSI(
            -quantity.SIValue,
            quantity.Unit
        );
    }

    public static Quantity<TKind> operator *(
        Quantity<TKind> a,
        double scalar)
    {
        return FromSI(
            a.SIValue * scalar,
            a.Unit
        );
    }

    public static Quantity<TKind> operator *(
        double scalar,
        Quantity<TKind> a)
    {
        return a * scalar;
    }

    public static Quantity<TKind> operator /(
        Quantity<TKind> a,
        double scalar)
    {
        return FromSI(
            a.SIValue / scalar,
            a.Unit
        );
    }

    public override string ToString() =>
        $"{Value} {Unit.Symbol}";
}