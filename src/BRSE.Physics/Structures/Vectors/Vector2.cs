using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Vector2<TKind> : IEquatable<Vector2<TKind>>
    where TKind : IQuantityKind
{
    public Quantity<TKind> X { get; }
    public Quantity<TKind> Y { get; }

    public Vector2(Quantity<TKind> x, Quantity<TKind> y)
    {
        X = x;
        Y = y;
    }

    public static Vector2<TKind> operator +(Vector2<TKind> left, Vector2<TKind> right)
    {
        return new(left.X + right.X, left.Y + right.Y);
    }

    public static Vector2<TKind> operator -(Vector2<TKind> left, Vector2<TKind> right)
    {
        return new(left.X - right.X, left.Y - right.Y);
    }

    public static Vector2<TKind> operator *(Vector2<TKind> vector, double scalar)
    {
        return new(vector.X * scalar, vector.Y * scalar);
    }

    public static Vector2<TKind> operator *(double scalar, Vector2<TKind> vector)
    {
        return vector * scalar;
    }

    public static Vector2<TKind> operator /(Vector2<TKind> vector, double scalar)
    {
        return new(vector.X / scalar, vector.Y / scalar);
    }

    public static Vector2<TKind> operator -(Vector2<TKind> vector)
    {
        return new(-vector.X, -vector.Y);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector2<TKind> other && Equals(other);
    }

    public bool Equals(Vector2<TKind> other)
    {
        return X.Equals(other.X) && Y.Equals(other.Y);
    }

    public static bool operator ==(Vector2<TKind> left, Vector2<TKind> right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vector2<TKind> left, Vector2<TKind> right)
    {
        return !left.Equals(right);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public override string ToString()
    {
        return $"Vector2({X}, {Y})";
    }
}

public static class Vector2Operations
{
    public static Vector2<TResult> Multiply<TScalar, TVector, TResult>(
        Quantity<TScalar> scalar,
        Vector2<TVector> vector,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, vector.X, resultUnit),
            QuantityOperations.Multiply(scalar, vector.Y, resultUnit));
    }
}
