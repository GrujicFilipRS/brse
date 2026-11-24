namespace BRSE.Core.Structures;

public struct Vector3
{
    public float X;
    public float Y;
    public float Z;

    public Vector3(float x, float y, float z)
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

    public static Vector3 operator *(Vector3 a, float scalar)
    {
        return new Vector3(a.X * scalar, a.Y * scalar, a.Z * scalar);
    }

    public static Vector3 operator *(float scalar, Vector3 vector)
    {
        return vector * scalar;
    }

    public static Vector3 operator /(Vector3 a, float scalar)
    {
        return new Vector3(a.X / scalar, a.Y / scalar, a.Z / scalar);
    }

    public float Dot(Vector3 other)
    {
        return X * other.X + Y * other.Y + Z * other.Z;
    }

    public static float Dot(Vector3 a, Vector3 b)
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

    public float Magnitude()
    {
        return MathF.Sqrt(SquaredMagnitude());
    }

    public float SquaredMagnitude()
    {
        return X * X + Y * Y + Z * Z;
    }

    public float SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector3 Normalize()
    {
        float magnitude = Magnitude();
        if (magnitude == 0f)
        {
            X = 0f;
            Y = 0f;
            Z = 0f;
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
        float squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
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
        float squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
            ? vector
            : vector - 2f * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector3 Reflect(Vector3 normal)
    {
        return Reflection(normal);
    }

    public float Distance(Vector3 other)
    {
        return Distance(this, other);
    }

    public static float Distance(Vector3 a, Vector3 b)
    {
        return (a - b).Magnitude();
    }

    public float AngleBetween(Vector3 other)
    {
        return AngleBetween(this, other);
    }

    public static float AngleBetween(Vector3 a, Vector3 b)
    {
        float denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0f)
        {
            return 0f;
        }

        float cosine = Math.Clamp(a.Dot(b) / denominator, -1f, 1f);
        return MathF.Acos(cosine);
    }

    public float Angle(Vector3 other)
    {
        return AngleBetween(other);
    }
}