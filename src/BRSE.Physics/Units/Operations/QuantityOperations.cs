/**
 * Provides operations for performing arithmetic on quantities of different kinds.
 */

using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Operations;

public static class QuantityOperations
{
    public static Quantity<TResult> Multiply<TLeft, TRight, TResult>(
        Quantity<TLeft> a,
        Quantity<TRight> b,
        Unit<TResult> resultUnit)
        where TLeft : IQuantityKind
        where TRight : IQuantityKind
        where TResult : IQuantityKind
    {
        Dimension expected =
            TLeft.Dimension + TRight.Dimension;

        if (expected != TResult.Dimension)
            throw new InvalidOperationException(
                $"Invalid multiplication dimensions. " +
                $"Expected {expected}, got {TResult.Dimension}."
            );

        return Quantity<TResult>.FromSI(
            a.SIValue * b.SIValue,
            resultUnit
        );
    }

    public static Quantity<TResult> Divide<TLeft, TRight, TResult>(
        Quantity<TLeft> a,
        Quantity<TRight> b,
        Unit<TResult> resultUnit)
        where TLeft : IQuantityKind
        where TRight : IQuantityKind
        where TResult : IQuantityKind
    {
        if (b.SIValue == 0)
            throw new DivideByZeroException();

        Dimension expected =
            TLeft.Dimension - TRight.Dimension;

        if (expected != TResult.Dimension)
            throw new InvalidOperationException(
                $"Invalid division dimensions. " +
                $"Expected {expected}, got {TResult.Dimension}."
            );

        return Quantity<TResult>.FromSI(
            a.SIValue / b.SIValue,
            resultUnit
        );
    }
}