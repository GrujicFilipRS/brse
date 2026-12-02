using System.Numerics;

namespace BRSE.Core.Structures;

public struct EulerAngles :
    IEquatable<EulerAngles>,
    IAdditionOperators<EulerAngles, EulerAngles, EulerAngles>,
    ISubtractionOperators<EulerAngles, EulerAngles, EulerAngles>,
    IUnaryNegationOperators<EulerAngles, EulerAngles>,
    IMultiplyOperators<EulerAngles, double, EulerAngles>,
    IDivisionOperators<EulerAngles, double, EulerAngles>
{
    public double Pitch;
    public double Yaw;
    public double Roll;

    public EulerAngles(double pitch, double yaw, double roll)
    {
        Pitch = pitch;
        Yaw = yaw;
        Roll = roll;
    }

    public override string ToString()
    {
        return $"EulerAngles({Pitch}, {Yaw}, {Roll})";
    }

    public static EulerAngles Zero => new(0d, 0d, 0d);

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

    public static EulerAngles operator *(EulerAngles angles, double scalar)
    {
        return new EulerAngles(
            angles.Pitch * scalar,
            angles.Yaw * scalar,
            angles.Roll * scalar);
    }

    public static EulerAngles operator *(double scalar, EulerAngles angles)
    {
        return angles * scalar;
    }

    public static EulerAngles operator /(EulerAngles angles, double scalar)
    {
        return new EulerAngles(
            angles.Pitch / scalar,
            angles.Yaw / scalar,
            angles.Roll / scalar);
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
            Pitch * Math.PI / 180d,
            Yaw * Math.PI / 180d,
            Roll * Math.PI / 180d);
    }

    public EulerAngles ToDegrees()
    {
        return new EulerAngles(
            Pitch * 180d / Math.PI,
            Yaw * 180d / Math.PI,
            Roll * 180d / Math.PI);
    }

    private static double WrapAngle(double angle, double minimum, double maximum)
    {
        double range = maximum - minimum;
        if (range <= 0d)
        {
            throw new ArgumentOutOfRangeException(nameof(maximum));
        }

        angle = (angle - minimum) % range;
        if (angle < 0d)
        {
            angle += range;
        }

        return angle + minimum;
    }

    public EulerAngles Normalize()
    {
        double wrappedPitch = WrapAngle(Pitch, -Math.PI, Math.PI);
        double wrappedYaw = WrapAngle(Yaw, -Math.PI, Math.PI);
        double wrappedRoll = WrapAngle(Roll, -Math.PI, Math.PI);
        return this = new EulerAngles(wrappedPitch, wrappedYaw, wrappedRoll);
    }

    public EulerAngles Normalized()
    {
        EulerAngles result = this;
        return result.Normalize();
    }

    public EulerAngles WrapAngles(double minimum, double maximum)
    {
        return this = new EulerAngles(
            WrapAngle(Pitch, minimum, maximum),
            WrapAngle(Yaw, minimum, maximum),
            WrapAngle(Roll, minimum, maximum));
    }

    public EulerAngles WrapAngles()
    {
        return WrapAngles(-Math.PI, Math.PI);
    }

    public static EulerAngles WrapAngles(
        EulerAngles angles,
        double minimum,
        double maximum)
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