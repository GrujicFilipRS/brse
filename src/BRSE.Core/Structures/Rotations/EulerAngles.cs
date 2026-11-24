namespace BRSE.Core.Structures;

public struct EulerAngles
{
    public float Pitch;
    public float Yaw;
    public float Roll;

    public EulerAngles(float pitch, float yaw, float roll)
    {
        Pitch = pitch;
        Yaw = yaw;
        Roll = roll;
    }

    public override string ToString()
    {
        return $"EulerAngles({Pitch}, {Yaw}, {Roll})";
    }

    public static EulerAngles Zero => new(0f, 0f, 0f);

    public static EulerAngles operator +(EulerAngles a, EulerAngles b)
    {
        return new EulerAngles(
            a.Pitch + b.Pitch,
            a.Yaw + b.Yaw,
            a.Roll + b.Roll);
    }

    public static EulerAngles operator -(EulerAngles a, EulerAngles b)
    {
        return new EulerAngles(
            a.Pitch - b.Pitch,
            a.Yaw - b.Yaw,
            a.Roll - b.Roll);
    }

    public static EulerAngles operator -(EulerAngles angles)
    {
        return new EulerAngles(-angles.Pitch, -angles.Yaw, -angles.Roll);
    }

    public static EulerAngles operator *(EulerAngles angles, float scalar)
    {
        return new EulerAngles(
            angles.Pitch * scalar,
            angles.Yaw * scalar,
            angles.Roll * scalar);
    }

    public static EulerAngles operator *(float scalar, EulerAngles angles)
    {
        return angles * scalar;
    }

    public static bool operator ==(EulerAngles a, EulerAngles b)
    {
        return a.Pitch == b.Pitch && a.Yaw == b.Yaw && a.Roll == b.Roll;
    }

    public static bool operator !=(EulerAngles a, EulerAngles b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is EulerAngles other && this == other;
    }

    public bool Equals(EulerAngles other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Pitch, Yaw, Roll);
    }

    public EulerAngles ToRadians()
    {
        return new EulerAngles(
            Pitch * MathF.PI / 180f,
            Yaw * MathF.PI / 180f,
            Roll * MathF.PI / 180f);
    }

    public EulerAngles ToDegrees()
    {
        return new EulerAngles(
            Pitch * 180f / MathF.PI,
            Yaw * 180f / MathF.PI,
            Roll * 180f / MathF.PI);
    }

    private static float WrapAngle(float angle, float minimum, float maximum)
    {
        float range = maximum - minimum;
        if (range <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(maximum));
        }

        angle = (angle - minimum) % range;
        if (angle < 0f)
        {
            angle += range;
        }

        return angle + minimum;
    }

    public EulerAngles Normalize()
    {
        float wrappedPitch = WrapAngle(Pitch, -MathF.PI, MathF.PI);
        float wrappedYaw = WrapAngle(Yaw, -MathF.PI, MathF.PI);
        float wrappedRoll = WrapAngle(Roll, -MathF.PI, MathF.PI);
        return this = new EulerAngles(wrappedPitch, wrappedYaw, wrappedRoll);
    }

    public EulerAngles Normalized()
    {
        EulerAngles result = this;
        return result.Normalize();
    }

    public EulerAngles WrapAngles(float minimum, float maximum)
    {
        return this = new EulerAngles(
            WrapAngle(Pitch, minimum, maximum),
            WrapAngle(Yaw, minimum, maximum),
            WrapAngle(Roll, minimum, maximum));
    }

    public EulerAngles WrapAngles()
    {
        return WrapAngles(-MathF.PI, MathF.PI);
    }

    public static EulerAngles WrapAngles(
        EulerAngles angles,
        float minimum,
        float maximum)
    {
        return angles.WrapAngles(minimum, maximum);
    }

    public static EulerAngles WrapAngles(EulerAngles angles)
    {
        return angles.WrapAngles();
    }

    public Quaternion ToQuaternion()
    {
        return Quaternion.FromEulerAngles(this);
    }

    public Matrix3x3 ToRotationMatrix()
    {
        return ToQuaternion().ToRotationMatrix();
    }

    public Matrix4x4 ToRotationMatrix4x4()
    {
        return ToQuaternion().ToRotationMatrix4x4();
    }

    public static EulerAngles FromQuaternion(Quaternion quaternion)
    {
        return quaternion.ToEulerAngles();
    }

    public static EulerAngles FromRotationMatrix(Matrix3x3 matrix)
    {
        return Quaternion.FromRotationMatrix(matrix).ToEulerAngles();
    }

    public static EulerAngles FromRotationMatrix(Matrix4x4 matrix)
    {
        return Quaternion.FromRotationMatrix(matrix).ToEulerAngles();
    }
}