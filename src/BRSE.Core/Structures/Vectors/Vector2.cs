namespace BRSE.Core.Structures;

public struct Vector2
{
    public float X;
    public float Y;

    public Vector2(float x, float y)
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

    public static Vector2 operator *(Vector2 vector, float scalar)
    {
        return new Vector2(vector.X * scalar, vector.Y * scalar);
    }

    public static Vector2 operator *(float scalar, Vector2 vector)
    {
        return vector * scalar;
    }

    public static Vector2 operator /(Vector2 vector, float scalar)
    {
        return new Vector2(vector.X / scalar, vector.Y / scalar);
    }

    public float Dot(Vector2 other)
    {
        return X * other.X + Y * other.Y;
    }

    public static float Dot(Vector2 a, Vector2 b)
    {
        return a.Dot(b);
    }

    public float Magnitude()
    {
        return MathF.Sqrt(SquaredMagnitude());
    }

    public float SquaredMagnitude()
    {
        return X * X + Y * Y;
    }

    public float SqrMagnitude()
    {
        return SquaredMagnitude();
    }

    public Vector2 Normalize()
    {
        float magnitude = Magnitude();
        if (magnitude == 0f)
        {
            X = 0f;
            Y = 0f;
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
        float squaredMagnitude = onNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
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
        float squaredMagnitude = normalizedNormal.SquaredMagnitude();
        return squaredMagnitude == 0f
            ? vector
            : vector - 2f * Dot(vector, normalizedNormal) * normalizedNormal;
    }

    public Vector2 Reflect(Vector2 normal)
    {
        return Reflection(normal);
    }

    public float Distance(Vector2 other)
    {
        return Distance(this, other);
    }

    public static float Distance(Vector2 a, Vector2 b)
    {
        return (a - b).Magnitude();
    }

    public float AngleBetween(Vector2 other)
    {
        return AngleBetween(this, other);
    }

    public static float AngleBetween(Vector2 a, Vector2 b)
    {
        float denominator = a.Magnitude() * b.Magnitude();
        if (denominator == 0f)
        {
            return 0f;
        }

        float cosine = Math.Clamp(a.Dot(b) / denominator, -1f, 1f);
        return MathF.Acos(cosine);
    }

    public float Angle(Vector2 other)
    {
        return AngleBetween(other);
    }
}