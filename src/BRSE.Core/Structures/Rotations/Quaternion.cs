using System.Numerics;

namespace BRSE.Core.Structures;

public struct Quaternion :
    IEquatable<Quaternion>,
    IAdditionOperators<Quaternion, Quaternion, Quaternion>,
    ISubtractionOperators<Quaternion, Quaternion, Quaternion>,
    IUnaryNegationOperators<Quaternion, Quaternion>,
    IMultiplyOperators<Quaternion, Quaternion, Quaternion>,
    IMultiplyOperators<Quaternion, double, Quaternion>,
    IDivisionOperators<Quaternion, Quaternion, Quaternion>,
    IDivisionOperators<Quaternion, double, Quaternion>
{
    public double X;
    public double Y;
    public double Z;
    public double W;

    public Quaternion(double x, double y, double z, double w)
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

    public static Quaternion Identity => new(0d, 0d, 0d, 1d);

    public static Quaternion operator +(Quaternion a, Quaternion b)
    {
        return new Quaternion(
            a.X + b.X,
            a.Y + b.Y,
            a.Z + b.Z,
            a.W + b.W);
    }

    public static Quaternion operator -(Quaternion a, Quaternion b)
    {
        return new Quaternion(
            a.X - b.X,
            a.Y - b.Y,
            a.Z - b.Z,
            a.W - b.W);
    }

    public static Quaternion operator -(Quaternion quaternion)
    {
        return new Quaternion(
            -quaternion.X,
            -quaternion.Y,
            -quaternion.Z,
            -quaternion.W);
    }

    public static Quaternion operator *(Quaternion a, Quaternion b)
    {
        return new Quaternion(
            a.W * b.X + a.X * b.W + a.Y * b.Z - a.Z * b.Y,
            a.W * b.Y - a.X * b.Z + a.Y * b.W + a.Z * b.X,
            a.W * b.Z + a.X * b.Y - a.Y * b.X + a.Z * b.W,
            a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z);
    }

    public static Quaternion operator *(Quaternion quaternion, double scalar)
    {
        return new Quaternion(
            quaternion.X * scalar,
            quaternion.Y * scalar,
            quaternion.Z * scalar,
            quaternion.W * scalar);
    }

    public static Quaternion operator *(double scalar, Quaternion quaternion)
    {
        return quaternion * scalar;
    }

    public static Quaternion operator /(Quaternion quaternion, double scalar)
    {
        return new Quaternion(
            quaternion.X / scalar,
            quaternion.Y / scalar,
            quaternion.Z / scalar,
            quaternion.W / scalar);
    }

    public static Quaternion operator /(Quaternion a, Quaternion b)
    {
        return a * b.Inverse();
    }

    public static Quaternion Add(Quaternion a, Quaternion b)
    {
        return a + b;
    }

    public static Quaternion Subtract(Quaternion a, Quaternion b)
    {
        return a - b;
    }

    public static Quaternion Multiply(Quaternion a, Quaternion b)
    {
        return a * b;
    }

    public static Quaternion Multiply(Quaternion quaternion, double scalar)
    {
        return quaternion * scalar;
    }

    public static Quaternion Divide(Quaternion quaternion, double scalar)
    {
        return quaternion / scalar;
    }

    public override bool Equals(object? obj)
    {
        return obj is Quaternion other && this == other;
    }

    public bool Equals(Quaternion other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z, W);
    }

    public static bool operator ==(Quaternion a, Quaternion b)
    {
        return a.X == b.X && a.Y == b.Y && a.Z == b.Z && a.W == b.W;
    }

    public static bool operator !=(Quaternion a, Quaternion b)
    {
        return !(a == b);
    }

    public static Quaternion FromAxisAngle(Vector3 axis, double angle)
    {
        double squaredLength = axis.SquaredMagnitude();
        if (squaredLength == 0d)
        {
            return Identity;
        }

        double inverseLength = 1d / Math.Sqrt(squaredLength);
        Vector3 normalizedAxis = axis * inverseLength;
        double halfAngle = angle * 0.5d;
        double sine = Math.Sin(halfAngle);
        double cosine = Math.Cos(halfAngle);

        return new Quaternion(
            normalizedAxis.X * sine,
            normalizedAxis.Y * sine,
            normalizedAxis.Z * sine,
            cosine);
    }

    public static Quaternion FromEulerAngles(EulerAngles angles)
    {
        double pitch = angles.Pitch * 0.5d;
        double yaw = angles.Yaw * 0.5d;
        double roll = angles.Roll * 0.5d;

        double sinPitch = Math.Sin(pitch);
        double cosPitch = Math.Cos(pitch);
        double sinYaw = Math.Sin(yaw);
        double cosYaw = Math.Cos(yaw);
        double sinRoll = Math.Sin(roll);
        double cosRoll = Math.Cos(roll);

        return new Quaternion(
            sinPitch * cosYaw * cosRoll - cosPitch * sinYaw * sinRoll,
            cosPitch * sinYaw * cosRoll + sinPitch * cosYaw * sinRoll,
            cosPitch * cosYaw * sinRoll - sinPitch * sinYaw * cosRoll,
            cosPitch * cosYaw * cosRoll + sinPitch * sinYaw * sinRoll);
    }

    public static Quaternion FromRotationMatrix(Matrix3x3 matrix)
    {
        double trace = matrix.M11 + matrix.M22 + matrix.M33;
        Quaternion quaternion;

        if (trace > 0d)
        {
            double scale = 2d * Math.Sqrt(trace + 1d);
            quaternion = new Quaternion(
                (matrix.M32 - matrix.M23) / scale,
                (matrix.M13 - matrix.M31) / scale,
                (matrix.M21 - matrix.M12) / scale,
                0.25d * scale);
        }
        else if (matrix.M11 > matrix.M22 && matrix.M11 > matrix.M33)
        {
            double scale = 2d * Math.Sqrt(1d + matrix.M11 - matrix.M22 - matrix.M33);
            quaternion = new Quaternion(
                0.25d * scale,
                (matrix.M21 + matrix.M12) / scale,
                (matrix.M31 + matrix.M13) / scale,
                (matrix.M23 - matrix.M32) / scale);
        }
        else if (matrix.M22 > matrix.M33)
        {
            double scale = 2d * Math.Sqrt(1d + matrix.M22 - matrix.M11 - matrix.M33);
            quaternion = new Quaternion(
                (matrix.M21 + matrix.M12) / scale,
                0.25d * scale,
                (matrix.M32 + matrix.M23) / scale,
                (matrix.M13 - matrix.M31) / scale);
        }
        else
        {
            double scale = 2d * Math.Sqrt(1d + matrix.M33 - matrix.M11 - matrix.M22);
            quaternion = new Quaternion(
                (matrix.M31 + matrix.M13) / scale,
                (matrix.M32 + matrix.M23) / scale,
                0.25d * scale,
                (matrix.M21 - matrix.M12) / scale);
        }

        return quaternion.Normalized();
    }

    public static Quaternion FromRotationMatrix(Matrix4x4 matrix)
    {
        return FromRotationMatrix(new Matrix3x3(
            matrix.M11, matrix.M12, matrix.M13,
            matrix.M21, matrix.M22, matrix.M23,
            matrix.M31, matrix.M32, matrix.M33));
    }

    public static Quaternion LookRotation(Vector3 forward, Vector3 up)
    {
        double forwardLengthSquared = forward.SquaredMagnitude();
        if (forwardLengthSquared == 0d)
        {
            throw new ArgumentException("Forward vector cannot be zero.", nameof(forward));
        }

        Vector3 normalizedForward = forward * (1d / Math.Sqrt(forwardLengthSquared));
        Vector3 normalizedUp = up.Normalized();
        if (normalizedUp.SquaredMagnitude() == 0d)
        {
            throw new ArgumentException("Up vector cannot be zero.", nameof(up));
        }

        Vector3 right = Vector3.Cross(normalizedUp, normalizedForward).Normalized();
        if (right.SquaredMagnitude() == 0d)
        {
            throw new ArgumentException("Forward and up vectors cannot be parallel.", nameof(up));
        }

        Vector3 correctedUp = Vector3.Cross(normalizedForward, right);
        Matrix3x3 rotation = new(
            right.X, correctedUp.X, normalizedForward.X,
            right.Y, correctedUp.Y, normalizedForward.Y,
            right.Z, correctedUp.Z, normalizedForward.Z);

        return FromRotationMatrix(rotation);
    }

    public Vector3 RotateVector(Vector3 vector)
    {
        Quaternion normalized = Normalized();
        Quaternion vectorQuaternion = new(vector.X, vector.Y, vector.Z, 0d);
        Quaternion conjugate = normalized.Conjugate();
        Quaternion rotated = normalized * vectorQuaternion * conjugate;
        return new Vector3(rotated.X, rotated.Y, rotated.Z);
    }

    public Matrix3x3 ToRotationMatrix()
    {
        Quaternion normalized = Normalized();
        double x = normalized.X;
        double y = normalized.Y;
        double z = normalized.Z;
        double w = normalized.W;

        double xSquared = x * x;
        double ySquared = y * y;
        double zSquared = z * z;
        double xy = x * y;
        double xz = x * z;
        double yz = y * z;
        double wx = w * x;
        double wy = w * y;
        double wz = w * z;

        return new Matrix3x3(
            1d - 2d * (ySquared + zSquared),
            2d * (xy - wz),
            2d * (xz + wy),
            2d * (xy + wz),
            1d - 2d * (xSquared + zSquared),
            2d * (yz - wx),
            2d * (xz - wy),
            2d * (yz + wx),
            1d - 2d * (xSquared + ySquared));
    }

    public Matrix4x4 ToRotationMatrix4x4()
    {
        Matrix3x3 rotation = ToRotationMatrix();
        return new Matrix4x4(
            rotation.M11, rotation.M12, rotation.M13, 0d,
            rotation.M21, rotation.M22, rotation.M23, 0d,
            rotation.M31, rotation.M32, rotation.M33, 0d,
            0d, 0d, 0d, 1d);
    }

    public EulerAngles ToEulerAngles()
    {
        Quaternion normalized = Normalized();

        double pitchSin = 2d * (normalized.W * normalized.X + normalized.Y * normalized.Z);
        double pitchCos = 1d - 2d * (normalized.X * normalized.X + normalized.Y * normalized.Y);
        double pitch = Math.Atan2(pitchSin, pitchCos);

        double yawSin = 2d * (normalized.W * normalized.Y - normalized.Z * normalized.X);
        double yaw = Math.Asin(Math.Clamp(yawSin, -1d, 1d));

        double rollSin = 2d * (normalized.W * normalized.Z + normalized.X * normalized.Y);
        double rollCos = 1d - 2d * (normalized.Y * normalized.Y + normalized.Z * normalized.Z);
        double roll = Math.Atan2(rollSin, rollCos);

        return new EulerAngles(pitch, yaw, roll);
    }

    public double Length => Math.Sqrt(LengthSquared);

    public double LengthSquared => X * X + Y * Y + Z * Z + W * W;

    public Quaternion Normalized()
    {
        double lengthSquared = LengthSquared;
        if (lengthSquared == 0d)
        {
            return new Quaternion();
        }

        double inverseLength = 1d / Math.Sqrt(lengthSquared);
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
        double lengthSquared = LengthSquared;
        if (lengthSquared == 0d)
        {
            throw new InvalidOperationException("Quaternion is zero and cannot be inverted.");
        }

        double inverseLengthSquared = 1d / lengthSquared;
        Quaternion conjugate = Conjugate();
        return new Quaternion(
            conjugate.X * inverseLengthSquared,
            conjugate.Y * inverseLengthSquared,
            conjugate.Z * inverseLengthSquared,
            conjugate.W * inverseLengthSquared);
    }

    public double Dot(Quaternion other)
    {
        return Dot(this, other);
    }

    public static double Dot(Quaternion a, Quaternion b)
    {
        return a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;
    }

    public bool IsNormalized()
    {
        return IsNormalized(this);
    }

    public static bool IsNormalized(Quaternion quaternion)
    {
        return Math.Abs(quaternion.LengthSquared - 1d) <= 1e-6d;
    }

    public bool IsIdentity()
    {
        return IsIdentity(this);
    }

    public static bool IsIdentity(Quaternion quaternion)
    {
        return
            Math.Abs(quaternion.X) <= 1e-6d &&
            Math.Abs(quaternion.Y) <= 1e-6d &&
            Math.Abs(quaternion.Z) <= 1e-6d &&
            Math.Abs(quaternion.W - 1d) <= 1e-6d;
    }
}