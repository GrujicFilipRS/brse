/**
 * Provides methods for converting quantities between different units of the same physical quantity kind.
 * The conversion is performed by first converting the source quantity to its SI equivalent and then converting it to the target unit.
 */

namespace BRSE.Physics.Units;

public static class UnitConverter
{
    public static Quantity<TKind> Convert<TKind>(
        Quantity<TKind> quantity,
        Unit<TKind> targetUnit)
        where TKind : IQuantityKind
    {
        return quantity.ToUnit(targetUnit);
    }

    public static double ConvertValue<TKind>(
        double value,
        Unit<TKind> sourceUnit,
        Unit<TKind> targetUnit)
        where TKind : IQuantityKind
    {
        double siValue = sourceUnit.ToSI(value);

        return targetUnit.FromSI(siValue);
    }
}