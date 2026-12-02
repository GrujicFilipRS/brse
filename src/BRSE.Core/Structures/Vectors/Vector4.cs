using System.Numerics;

namespace BRSE.Core.Structures;

public struct Vector4 :
    IEquatable<Vector4>,
    IAdditionOperators<Vector4, Vector4, Vector4>,
    ISubtractionOperators<Vector4, Vector4, Vector4>,
    IUnaryNegationOperators<Vector4, Vector4>,
    IMultiplyOperators<Vector4, double, Vector4>,
    IDivisionOperators<Vector4, double, Vector4>
{
    public double X;
    public double Y;
    public double Z;
    public double W;

    public Vector4(double x, double y, double z, double w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public override string ToString()
    {
        return $"Vector4({X}, {Y}, {Z}, {W})";
    }

    public static Vector4 operator +(Vector4 a, Vector4 b)
    {
        return new Vector4(a.X + b.X, a.Y + b.Y, a.Z + b.Z, a.W + b.W);
    }

    public static Vector4 operator -(Vector4 a, Vector4 b)
    {
        return new Vector4(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);
    }

    public static Vector4 operator -(Vector4 vector)
    {
        return new Vector4(-vector.X, -vector.Y, -vector.Z, -vector.W);
    }

    public static Vector4 operator *(Vector4 vector, double scalar)
    {
        return new Vector4(vector.X * scalar, vector.Y * scalar, vector.Z * scalar, vector.W * scalar);
    }

    public static Vector4 operator *(double scalar, Vector4 vector)
    {
        return vector * scalar;
    }

    public static Vector4 operator /(Vector4 vector, double scalar)
    {
        return new Vector4(vector.X / scalar, vector.Y / scalar, vector.Z / scalar, vector.W / scalar);
    }

    public static bool operator ==(Vector4 a, Vector4 b)
    {
        return a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
    }

    public static bool operator !=(Vector4 a, Vector4 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector4 other && this == other;
    }

    public bool Equals(Vector4 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }

    public double Dot(Vector4 other)
    {
        return X * other.X + Y * other.Y + Z * other.Z + W * other.W;
    }

    public static double Dot(Vector4 a, Vector4 b)
    {
        return a.Dot(b);
    }

    public double Magnitude()
    {
        return Math.Sqrt(SquaredMagnitude());
    }

    public double SquaredMagnitude()
    {
        return X * X + Y * Y + Z * Z + W * W;
    }

    public double SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector4 Normalize()
    {
        double magnitude = Magnitude();
        if (magnitude == 0d)
        {
            X = 0d;
            Y = 0d;
            Z = 0d;
            W = 0d;
            return this;
        }

        return this = this / magnitude;
    }

    public Vector4 Normalized()
    {
        Vector4 result = this;
        return result.Normalize();
    }

    public Vector4 Projection(Vector4 onNormal)
    {
        return Projection(this, onNormal);
    }

    public static Vector4 Projection(Vector4 vector, Vector4 onNormal)
    {
        double squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? new Vector4()
            : onNormal * (Dot(vector, onNormal) / squaredMagnitude);
    }

    public Vector4 Project(Vector4 onNormal)
    {
        return Projection(onNormal);
    }

    public Vector4 Reflection(Vector4 normal)
    {
        return Reflection(this, normal);
    }

    public static Vector4 Reflection(Vector4 vector, Vector4 normal)
    {
        Vector4 normalizedNormal = normal.Normalized();
        double squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0d
            ? vector
            : vector - 2d * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector4 Reflect(Vector4 normal)
    {
        return Reflection(normal);
    }

    public double Distance(Vector4 other)
    {
        return Distance(this, other);
    }

    public static double Distance(Vector4 a, Vector4 b)
    {
        return (a - b).Magnitude();
    }

    public double AngleBetween(Vector4 other)
    {
        return AngleBetween(this, other);
    }

    public static double AngleBetween(Vector4 a, Vector4 b)
    {
        double denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0d)
        {
            return 0d;
        }

        double cosine = Math.Clamp(a.Dot(b) / denominator, -1d, 1d);
        return Math.Acos(cosine);
    }

    public double Angle(Vector4 other)
    {
        return AngleBetween(other);
    }
}