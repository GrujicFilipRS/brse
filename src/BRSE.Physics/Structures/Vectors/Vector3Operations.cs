using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public static class Vector3Operations
{
    public static Vector3<TResult> Multiply<TScalar, TVector, TResult>(
        Quantity<TScalar> scalar,
        Vector3<TVector> vector,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, vector.X, resultUnit),
            QuantityOperations.Multiply(scalar, vector.Y, resultUnit),
            QuantityOperations.Multiply(scalar, vector.Z, resultUnit));
    }
}
