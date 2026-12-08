using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Vector3<TKind>
    where TKind : IQuantityKind
{
    public Quantity<TKind> X { get; }
    public Quantity<TKind> Y { get; }
    public Quantity<TKind> Z { get; }

    public Vector3(
        Quantity<TKind> x,
        Quantity<TKind> y,
        Quantity<TKind> z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static Vector3<TKind> operator +(Vector3<TKind> left, Vector3<TKind> right)
    {
        return new(
            left.X + right.X,
            left.Y + right.Y,
            left.Z + right.Z);
    }

    public static Vector3<TKind> operator -(Vector3<TKind> left, Vector3<TKind> right)
    {
        return new(
            left.X - right.X,
            left.Y - right.Y,
            left.Z - right.Z);
    }

    public static Vector3<TKind> operator *(Vector3<TKind> vector, double scalar)
    {
        return new(
            vector.X * scalar,
            vector.Y * scalar,
            vector.Z * scalar);
    }

    public static Vector3<TKind> operator *(double scalar, Vector3<TKind> vector)
    {
        return vector * scalar;
    }

    public static Vector3<TKind> operator /(Vector3<TKind> vector, double scalar)
    {
        return new(
            vector.X / scalar,
            vector.Y / scalar,
            vector.Z / scalar);
    }

    public static Vector3<TKind> operator -(Vector3<TKind> vector)
    {
        return new(
            -vector.X,
            -vector.Y,
            -vector.Z
        );
    }
}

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
