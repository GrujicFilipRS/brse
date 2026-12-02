using System.Numerics;

namespace BRSE.Core.Structures;

public struct Vector2 :
    IEquatable<Vector2>,
    IAdditionOperators<Vector2, Vector2, Vector2>,
    ISubtractionOperators<Vector2, Vector2, Vector2>,
    IUnaryNegationOperators<Vector2, Vector2>,
    IMultiplyOperators<Vector2, double, Vector2>,
    IDivisionOperators<Vector2, double, Vector2>
{
    public double X;
    public double Y;

    public Vector2(double x, double y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"Vector2({X}, {Y})";
    }

    public static Vector2 operator +(Vector2 a, Vector2 b)
    {
        return new Vector2(a.X + b.X, a.Y + b.Y);
    }

    public static Vector2 operator -(Vector2 a, Vector2 b)
    {
        return new Vector2(a.X - b.X, a.Y - b.Y);
    }

    public static Vector2 operator -(Vector2 vector)
    {
        return new Vector2(-vector.X, -vector.Y);
    }

    public static Vector2 operator *(Vector2 vector, double scalar)
    {
        return new Vector2(vector.X * scalar, vector.Y * scalar);
    }

    public static Vector2 operator *(double scalar, Vector2 vector)
    {
        return vector * scalar;
    }

    public static Vector2 operator /(Vector2 vector, double scalar)
    {
        return new Vector2(vector.X / scalar, vector.Y / scalar);
    }

    public static bool operator ==(Vector2 a, Vector2 b)
    {
        return a.X == b.X && a.Y == b.Y;
    }

    public static bool operator !=(Vector2 a, Vector2 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector2 other && this == other;
    }

    public bool Equals(Vector2 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    public double Dot(Vector2 other)
    {
        return X * other.X + Y * other.Y;
    }

    public static double Dot(Vector2 a, Vector2 b)
    {
        return a.Dot(b);
    }

    public double Magnitude()
    {
        return Math.Sqrt(SquaredMagnitude());
    }

    public double SquaredMagnitude()
    {
        return X * X + Y * Y;
    }

    public double SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector2 Normalize()
    {
        double magnitude = Magnitude();
        if (magnitude == 0d)
        {
            X = 0d;
            Y = 0d;
            return this;
        }

        return this = this / magnitude;
    }

    public Vector2 Normalized()
    {
        Vector2 result = this;
        return result.Normalize();
    }

    public Vector2 Projection(Vector2 onNormal)
    {
        return Projection(this, onNormal);
    }

    public static Vector2 Projection(Vector2 vector, Vector2 onNormal)
    {
        double squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? new Vector2()
            : onNormal * (Dot(vector, onNormal) / squaredMagnitude);
    }

    public Vector2 Project(Vector2 onNormal)
    {
        return Projection(onNormal);
    }

    public Vector2 Reflection(Vector2 normal)
    {
        return Reflection(this, normal);
    }

    public static Vector2 Reflection(Vector2 vector, Vector2 normal)
    {
        Vector2 normalizedNormal = normal.Normalized();
        double squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? vector
            : vector - 2d * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector2 Reflect(Vector2 normal)
    {
        return Reflection(normal);
    }

    public double Distance(Vector2 other)
    {
        return Distance(this, other);
    }

    public static double Distance(Vector2 a, Vector2 b)
    {
        return (a - b).Magnitude();
    }

    public double AngleBetween(Vector2 other)
    {
        return AngleBetween(this, other);
    }

    public static double AngleBetween(Vector2 a, Vector2 b)
    {
        double denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0d)
        {
            return 0d;
        }

        double cosine = Math.Clamp(a.Dot(b) / denominator, -1d, 1d);
        return Math.Acos(cosine);
    }

    public double Angle(Vector2 other)
    {
        return AngleBetween(other);
    }
}