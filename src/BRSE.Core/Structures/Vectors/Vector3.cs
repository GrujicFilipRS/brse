using System.Numerics;

namespace BRSE.Core.Structures;

public struct Vector3 :
    IEquatable<Vector3>,
    IAdditionOperators<Vector3, Vector3, Vector3>,
    ISubtractionOperators<Vector3, Vector3, Vector3>,
    IUnaryNegationOperators<Vector3, Vector3>,
    IMultiplyOperators<Vector3, double, Vector3>,
    IDivisionOperators<Vector3, double, Vector3>
{
    public double X;
    public double Y;
    public double Z;

    public Vector3(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override string ToString()
    {
        return $"Vector3({X}, {Y}, {Z})";
    }

    public static Vector3 operator +(Vector3 a, Vector3 b)
    {
        return new Vector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    }

    public static Vector3 operator -(Vector3 a, Vector3 b)
    {
        return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    }

    public static Vector3 operator -(Vector3 vector)
    {
        return new Vector3(-vector.X, -vector.Y, -vector.Z);
    }

    public static Vector3 operator *(Vector3 a, double scalar)
    {
        return new Vector3(a.X * scalar, a.Y * scalar, a.Z * scalar);
    }

    public static Vector3 operator *(double scalar, Vector3 vector)
    {
        return vector * scalar;
    }

    public static Vector3 operator /(Vector3 a, double scalar)
    {
        return new Vector3(a.X / scalar, a.Y / scalar, a.Z / scalar);
    }

    public static bool operator ==(Vector3 a, Vector3 b)
    {
        return a.X == b.X && a.Y == b.Y && a.Z == b.Z;
    }

    public static bool operator !=(Vector3 a, Vector3 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector3 other && this == other;
    }

    public bool Equals(Vector3 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    public double Dot(Vector3 other)
    {
        return X * other.X + Y * other.Y + Z * other.Z;
    }

    public static double Dot(Vector3 a, Vector3 b)
    {
        return a.Dot(b);
    }

    public Vector3 Cross(Vector3 other)
    {
        return Cross(this, other);
    }

    public static Vector3 Cross(Vector3 a, Vector3 b)
    {
        return new Vector3(
            a.Y * b.Z - a.Z * b.Y,
            a.Z * b.X - a.X * b.Z,
            a.X * b.Y - a.Y * b.X);
    }

    public double Magnitude()
    {
        return Math.Sqrt(SquaredMagnitude());
    }

    public double SquaredMagnitude()
    {
        return X * X + Y * Y + Z * Z;
    }

    public double SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector3 Normalize()
    {
        double magnitude = Magnitude();
        if (magnitude == 0d)
        {
            X = 0d;
            Y = 0d;
            Z = 0d;
            return this;
        }

        return this = this / magnitude;
    }

    public Vector3 Normalized()
    {
        Vector3 result = this;
        return result.Normalize();
    }

    public Vector3 Projection(Vector3 onNormal)
    {
        return Projection(this, onNormal);
    }

    public static Vector3 Projection(Vector3 vector, Vector3 onNormal)
    {
        double squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? new Vector3()
            : onNormal * (Dot(vector, onNormal) / squaredMagnitude);
    }

    public Vector3 Project(Vector3 onNormal)
    {
        return Projection(onNormal);
    }

    public Vector3 Reflection(Vector3 normal)
    {
        return Reflection(this, normal);
    }

    public static Vector3 Reflection(Vector3 vector, Vector3 normal)
    {
        Vector3 normalizedNormal = normal.Normalized();
        double squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? vector
            : vector - 2d * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector3 Reflect(Vector3 normal)
    {
        return Reflection(normal);
    }

    public double Distance(Vector3 other)
    {
        return Distance(this, other);
    }

    public static double Distance(Vector3 a, Vector3 b)
    {
        return (a - b).Magnitude();
    }

    public double AngleBetween(Vector3 other)
    {
        return AngleBetween(this, other);
    }

    public static double AngleBetween(Vector3 a, Vector3 b)
    {
        double denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0d)
        {
            return 0d;
        }

        double cosine = Math.Clamp(a.Dot(b) / denominator, -1d, 1d);
        return Math.Acos(cosine);
    }

    public double Angle(Vector3 other)
    {
        return AngleBetween(other);
    }
}