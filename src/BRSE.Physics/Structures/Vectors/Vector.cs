using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Vector<TKind> : IEquatable<Vector<TKind>>
    where TKind : IQuantityKind
{
    public int N { get; }
    public Quantity<TKind>[] Values { get; }

    public Vector(int n)
    {
        if (n < 0)
            throw new ArgumentOutOfRangeException(nameof(n));

        N = n;
        Values = new Quantity<TKind>[n];
    }

    public Vector(Quantity<TKind>[] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        N = values.Length;
        Values = values;
    }

    public static Vector<TKind> operator +(Vector<TKind> left, Vector<TKind> right)
    {
        if (left.N != right.N)
            throw new ArgumentException("Vectors must have the same dimension for addition.");

        Quantity<TKind>[] result = new Quantity<TKind>[left.N];
        for (int i = 0; i < left.N; i++)
            result[i] = left.Values[i] + right.Values[i];

        return new(result);
    }

    public static Vector<TKind> operator -(Vector<TKind> left, Vector<TKind> right)
    {
        if (left.N != right.N)
            throw new ArgumentException("Vectors must have the same dimension for subtraction.");

        Quantity<TKind>[] result = new Quantity<TKind>[left.N];
        for (int i = 0; i < left.N; i++)
            result[i] = left.Values[i] - right.Values[i];

        return new(result);
    }

    public static Vector<TKind> operator -(Vector<TKind> vector)
    {
        Quantity<TKind>[] result = new Quantity<TKind>[vector.N];
        for (int i = 0; i < vector.N; i++)
            result[i] = -vector.Values[i];

        return new(result);
    }

    public static Vector<TKind> operator *(Vector<TKind> vector, double scalar)
    {
        Quantity<TKind>[] result = new Quantity<TKind>[vector.N];
        for (int i = 0; i < vector.N; i++)
            result[i] = vector.Values[i] * scalar;

        return new(result);
    }

    public static Vector<TKind> operator *(double scalar, Vector<TKind> vector)
    {
        return vector * scalar;
    }

    public static Vector<TKind> operator /(Vector<TKind> vector, double scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Cannot divide by zero.");

        Quantity<TKind>[] result = new Quantity<TKind>[vector.N];
        for (int i = 0; i < vector.N; i++)
            result[i] = vector.Values[i] / scalar;

        return new(result);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector<TKind> other && Equals(other);
    }

    public bool Equals(Vector<TKind> other)
    {
        if (N != other.N)
            return false;

        for (int i = 0; i < N; i++)
        {
            if (!Values[i].Equals(other.Values[i]))
                return false;
        }

        return true;
    }

    public static bool operator ==(Vector<TKind> left, Vector<TKind> right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vector<TKind> left, Vector<TKind> right)
    {
        return !left.Equals(right);
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(N);
        foreach (Quantity<TKind> value in Values)
            hash.Add(value);
        return hash.ToHashCode();
    }

    public override string ToString()
    {
        return $"Vector({string.Join(", ", Values)})";
    }
}

public static class VectorOperations
{
    public static Vector<TResult> Multiply<TScalar, TVector, TResult>(
        Quantity<TScalar> scalar,
        Vector<TVector> vector,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        Quantity<TResult>[] result = new Quantity<TResult>[vector.N];
        for (int i = 0; i < vector.N; i++)
            result[i] = QuantityOperations.Multiply(scalar, vector.Values[i], resultUnit);

        return new(result);
    }
}
