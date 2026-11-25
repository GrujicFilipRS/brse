/**
 * Provides methods for converting quantities between different units of the same physical quantity kind.
 * The conversion is performed by first converting the source quantity to its SI equivalent and then converting it to the target unit.
 */

using BSRE.Physics.Units.Core;
using BSRE.Physics.Units.Quantities;

namespace BSRE.Physics.Units.Conversion;

public static class UnitConverter
{
    public static Quantity<TKind> Convert<TKind>(
        Quantity<TKind> quantity,
        Unit<TKind> targetUnit)
        where TKind : IQuantityKind
    {
        return quantity.ToUnit(targetUnit);
    }

    public static float ConvertValue<TKind>(
        float value,
        Unit<TKind> sourceUnit,
        Unit<TKind> targetUnit)
        where TKind : IQuantityKind
    {
        float siValue = sourceUnit.ToSI(value);

        return targetUnit.FromSI(siValue);
    }
}