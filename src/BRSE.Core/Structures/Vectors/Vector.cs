using System.Numerics;

namespace BRSE.Core.Structures;

public struct Vector :
    IEquatable<Vector>,
    IAdditionOperators<Vector, Vector, Vector>,
    ISubtractionOperators<Vector, Vector, Vector>,
    IUnaryNegationOperators<Vector, Vector>,
    IMultiplyOperators<Vector, double, Vector>,
    IDivisionOperators<Vector, double, Vector>
{
    public int N { get; }
    public double[] Values { get; set; }

    public Vector(int n)
    {
        N = n;
        Values = new double[n];
    }

    public Vector(double[] values)
    {
        N = values.Length;
        Values = values;
    }

    public override string ToString()
    {
        return $"Vector({string.Join(", ", Values)})";
    }

    public static Vector operator +(Vector a, Vector b)
    {
        if (a.N != b.N)
            throw new ArgumentException("Vectors must have the same dimension for addition.");

        double[] resultValues = new double[a.N];
        for (int i = 0; i < a.N; i++)
        {
            resultValues[i] = a.Values[i] + b.Values[i];
        }
        return new Vector(resultValues);
    }

    public static Vector operator -(Vector a, Vector b)
    {
        if (a.N != b.N)
            throw new ArgumentException("Vectors must have the same dimension for subtraction.");

        double[] resultValues = new double[a.N];
        for (int i = 0; i < a.N; i++)
        {
            resultValues[i] = a.Values[i] - b.Values[i];
        }
        return new Vector(resultValues);
    }

    public static Vector operator -(Vector vector)
    {
        double[] resultValues = new double[vector.N];
        for (int i = 0; i < vector.N; i++)
        {
            resultValues[i] = -vector.Values[i];
        }
        return new Vector(resultValues);
    }

    public static Vector operator *(Vector vector, double scalar)
    {
        double[] resultValues = new double[vector.N];
        for (int i = 0; i < vector.N; i++)
        {
            resultValues[i] = vector.Values[i] * scalar;
        }
        return new Vector(resultValues);
    }

    public static Vector operator *(double scalar, Vector vector)
    {
        return vector * scalar;
    }

    public static Vector operator /(Vector vector, double scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Cannot divide by zero.");

        double[] resultValues = new double[vector.N];
        for (int i = 0; i < vector.N; i++)
        {
            resultValues[i] = vector.Values[i] / scalar;
        }
        return new Vector(resultValues);
    }

    public static bool operator ==(Vector a, Vector b)
    {
        if (a.N != b.N)
            return false;

        for (int i = 0; i < a.N; i++)
        {
            if (a.Values[i] != b.Values[i])
                return false;
        }
        return true;
    }

    public static bool operator !=(Vector a, Vector b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector other && this == other;
    }

    public bool Equals(Vector other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (var value in Values)
        {
            hash = hash * 31 + value.GetHashCode();
        }
        return hash;
    }
}