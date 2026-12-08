using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Vector4<TKind> : IEquatable<Vector4<TKind>>
    where TKind : IQuantityKind
{
    public Quantity<TKind> X { get; }
    public Quantity<TKind> Y { get; }
    public Quantity<TKind> Z { get; }
    public Quantity<TKind> W { get; }

    public Vector4(
        Quantity<TKind> x,
        Quantity<TKind> y,
        Quantity<TKind> z,
        Quantity<TKind> w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public static Vector4<TKind> operator +(Vector4<TKind> left, Vector4<TKind> right)
    {
        return new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);
    }

    public static Vector4<TKind> operator -(Vector4<TKind> left, Vector4<TKind> right)
    {
        return new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);
    }

    public static Vector4<TKind> operator *(Vector4<TKind> vector, double scalar)
    {
        return new(vector.X * scalar, vector.Y * scalar, vector.Z * scalar, vector.W * scalar);
    }

    public static Vector4<TKind> operator *(double scalar, Vector4<TKind> vector)
    {
        return vector * scalar;
    }

    public static Vector4<TKind> operator /(Vector4<TKind> vector, double scalar)
    {
        return new(vector.X / scalar, vector.Y / scalar, vector.Z / scalar, vector.W / scalar);
    }

    public static Vector4<TKind> operator -(Vector4<TKind> vector)
    {
        return new(-vector.X, -vector.Y, -vector.Z, -vector.W);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector4<TKind> other && Equals(other);
    }

    public bool Equals(Vector4<TKind> other)
    {
        return X.Equals(other.X) &&
               Y.Equals(other.Y) &&
               Z.Equals(other.Z) &&
               W.Equals(other.W);
    }

    public static bool operator ==(Vector4<TKind> left, Vector4<TKind> right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vector4<TKind> left, Vector4<TKind> right)
    {
        return !left.Equals(right);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }

    public override string ToString()
    {
        return $"Vector4({X}, {Y}, {Z}, {W})";
    }
}

public static class Vector4Operations
{
    public static Vector4<TResult> Multiply<TScalar, TVector, TResult>(
        Quantity<TScalar> scalar,
        Vector4<TVector> vector,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, vector.X, resultUnit),
            QuantityOperations.Multiply(scalar, vector.Y, resultUnit),
            QuantityOperations.Multiply(scalar, vector.Z, resultUnit),
            QuantityOperations.Multiply(scalar, vector.W, resultUnit));
    }
}
