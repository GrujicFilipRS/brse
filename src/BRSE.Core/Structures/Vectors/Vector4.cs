namespace BRSE.Core.Structures;

public struct Vector4
{
    public float X;
    public float Y;
    public float Z;
    public float W;

    public Vector4(float x, float y, float z, float w)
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

    public static Vector4 operator *(Vector4 vector, float scalar)
    {
        return new Vector4(vector.X * scalar, vector.Y * scalar, vector.Z * scalar, vector.W * scalar);
    }

    public static Vector4 operator *(float scalar, Vector4 vector)
    {
        return vector * scalar;
    }

    public static Vector4 operator /(Vector4 vector, float scalar)
    {
        return new Vector4(vector.X / scalar, vector.Y / scalar, vector.Z / scalar, vector.W / scalar);
    }

    public float Dot(Vector4 other)
    {
        return X * other.X + Y * other.Y + Z * other.Z + W * other.W;
    }

    public static float Dot(Vector4 a, Vector4 b)
    {
        return a.Dot(b);
    }

    public float Magnitude()
    {
        return MathF.Sqrt(SquaredMagnitude());
    }

    public float SquaredMagnitude()
    {
        return X * X + Y * Y + Z * Z + W * W;
    }

    public float SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector4 Normalize()
    {
        float magnitude = Magnitude();
        if (magnitude == 0f)
        {
            X = 0f;
            Y = 0f;
            Z = 0f;
            W = 0f;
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
        float squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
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
        float squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
            ? vector
            : vector - 2f * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector4 Reflect(Vector4 normal)
    {
        return Reflection(normal);
    }

    public float Distance(Vector4 other)
    {
        return Distance(this, other);
    }

    public static float Distance(Vector4 a, Vector4 b)
    {
        return (a - b).Magnitude();
    }

    public float AngleBetween(Vector4 other)
    {
        return AngleBetween(this, other);
    }

    public static float AngleBetween(Vector4 a, Vector4 b)
    {
        float denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0f)
        {
            return 0f;
        }

        float cosine = Math.Clamp(a.Dot(b) / denominator, -1f, 1f);
        return MathF.Acos(cosine);
    }

    public float Angle(Vector4 other)
    {
        return AngleBetween(other);
    }
}