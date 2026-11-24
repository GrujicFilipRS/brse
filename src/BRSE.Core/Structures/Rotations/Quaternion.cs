namespace BRSE.Core.Structures;

public struct Quaternion
{
    public float X;
    public float Y;
    public float Z;
    public float W;

    public Quaternion(float x, float y, float z, float w)
    {
        X = x;
        Y = y;
        Z = z;
        W = w;
    }

    public override string ToString()
    {
        return $"Quaternion({X}, {Y}, {Z}, {W})";
    }

    public static Quaternion Identity => new(0f, 0f, 0f, 1f);

    public float Length => MathF.Sqrt(LengthSquared);

    public float LengthSquared => X * X + Y * Y + Z * Z + W * W;

    public Quaternion Normalized()
    {
        float lengthSquared = LengthSquared;
        if (lengthSquared == 0f)
        {
            return new Quaternion();
        }

        float inverseLength = 1f / MathF.Sqrt(lengthSquared);
        return new Quaternion(
            X * inverseLength,
            Y * inverseLength,
            Z * inverseLength,
            W * inverseLength);
    }

    public Quaternion Conjugate()
    {
        return new Quaternion(-X, -Y, -Z, W);
    }

    public Quaternion Inverse()
    {
        float lengthSquared = LengthSquared;
        if (lengthSquared == 0f)
        {
            throw new InvalidOperationException("Quaternion is zero and cannot be inverted.");
        }

        float inverseLengthSquared = 1f / lengthSquared;
        Quaternion conjugate = Conjugate();
        return new Quaternion(
            conjugate.X * inverseLengthSquared,
            conjugate.Y * inverseLengthSquared,
            conjugate.Z * inverseLengthSquared,
            conjugate.W * inverseLengthSquared);
    }

    public float Dot(Quaternion other)
    {
        return Dot(this, other);
    }

    public static float Dot(Quaternion a, Quaternion b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    }

    public bool IsNormalized()
    {
        return IsNormalized(this);
    }

    public static bool IsNormalized(Quaternion quaternion)
    {
        return MathF.Abs(quaternion.LengthSquared - 1f) <= 1e-6f;
    }

    public bool IsIdentity()
    {
        return IsIdentity(this);
    }

    public static bool IsIdentity(Quaternion quaternion)
    {
        return
            MathF.Abs(quaternion.X) <= 1e-6f &&
            MathF.Abs(quaternion.Y) <= 1e-6f &&
            MathF.Abs(quaternion.Z) <= 1e-6f &&
            MathF.Abs(quaternion.W - 1f) <= 1e-6f;
    }
}