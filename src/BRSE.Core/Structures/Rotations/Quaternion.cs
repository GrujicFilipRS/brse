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

    public static Quaternion operator *(Quaternion quaternion, float scalar)
    {
        return new Quaternion(
            quaternion.X * scalar,
            quaternion.Y * scalar,
            quaternion.Z * scalar,
            quaternion.W * scalar);
    }

    public static Quaternion operator *(float scalar, Quaternion quaternion)
    {
        return quaternion * scalar;
    }

    public static Quaternion operator /(Quaternion quaternion, float scalar)
    {
        return new Quaternion(
            quaternion.X / scalar,
            quaternion.Y / scalar,
            quaternion.Z / scalar,
            quaternion.W / scalar);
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

    public static Quaternion Multiply(Quaternion quaternion, float scalar)
    {
        return quaternion * scalar;
    }

    public static Quaternion Divide(Quaternion quaternion, float scalar)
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

    public static Quaternion FromAxisAngle(Vector3 axis, float angle)
    {
        float squaredLength = axis.SquaredMagnitude();
        if (squaredLength == 0f)
        {
            return Identity;
        }

        float inverseLength = 1f / MathF.Sqrt(squaredLength);
        Vector3 normalizedAxis = axis * inverseLength;
        float halfAngle = angle * 0.5f;
        float sine = MathF.Sin(halfAngle);
        float cosine = MathF.Cos(halfAngle);

        return new Quaternion(
            normalizedAxis.X * sine,
            normalizedAxis.Y * sine,
            normalizedAxis.Z * sine,
            cosine);
    }

    public static Quaternion FromEulerAngles(EulerAngles angles)
    {
        float pitch = angles.Pitch * 0.5f;
        float yaw = angles.Yaw * 0.5f;
        float roll = angles.Roll * 0.5f;

        float sinPitch = MathF.Sin(pitch);
        float cosPitch = MathF.Cos(pitch);
        float sinYaw = MathF.Sin(yaw);
        float cosYaw = MathF.Cos(yaw);
        float sinRoll = MathF.Sin(roll);
        float cosRoll = MathF.Cos(roll);

        return new Quaternion(
            sinPitch * cosYaw * cosRoll - cosPitch * sinYaw * sinRoll,
            cosPitch * sinYaw * cosRoll + sinPitch * cosYaw * sinRoll,
            cosPitch * cosYaw * sinRoll - sinPitch * sinYaw * cosRoll,
            cosPitch * cosYaw * cosRoll + sinPitch * sinYaw * sinRoll);
    }

    public static Quaternion FromRotationMatrix(Matrix3x3 matrix)
    {
        float trace = matrix.M11 + matrix.M22 + matrix.M33;
        Quaternion quaternion;

        if (trace > 0f)
        {
            float scale = 2f * MathF.Sqrt(trace + 1f);
            quaternion = new Quaternion(
                (matrix.M32 - matrix.M23) / scale,
                (matrix.M13 - matrix.M31) / scale,
                (matrix.M21 - matrix.M12) / scale,
                0.25f * scale);
        }
        else if (matrix.M11 > matrix.M22 && matrix.M11 > matrix.M33)
        {
            float scale = 2f * MathF.Sqrt(1f + matrix.M11 - matrix.M22 - matrix.M33);
            quaternion = new Quaternion(
                0.25f * scale,
                (matrix.M21 + matrix.M12) / scale,
                (matrix.M31 + matrix.M13) / scale,
                (matrix.M23 - matrix.M32) / scale);
        }
        else if (matrix.M22 > matrix.M33)
        {
            float scale = 2f * MathF.Sqrt(1f + matrix.M22 - matrix.M11 - matrix.M33);
            quaternion = new Quaternion(
                (matrix.M21 + matrix.M12) / scale,
                0.25f * scale,
                (matrix.M32 + matrix.M23) / scale,
                (matrix.M13 - matrix.M31) / scale);
        }
        else
        {
            float scale = 2f * MathF.Sqrt(1f + matrix.M33 - matrix.M11 - matrix.M22);
            quaternion = new Quaternion(
                (matrix.M31 + matrix.M13) / scale,
                (matrix.M32 + matrix.M23) / scale,
                0.25f * scale,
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
        float forwardLengthSquared = forward.SquaredMagnitude();
        if (forwardLengthSquared == 0f)
        {
            throw new ArgumentException("Forward vector cannot be zero.", nameof(forward));
        }

        Vector3 normalizedForward = forward * (1f / MathF.Sqrt(forwardLengthSquared));
        Vector3 normalizedUp = up.Normalized();
        if (normalizedUp.SquaredMagnitude() == 0f)
        {
            throw new ArgumentException("Up vector cannot be zero.", nameof(up));
        }

        Vector3 right = Vector3.Cross(normalizedUp, normalizedForward).Normalized();
        if (right.SquaredMagnitude() == 0f)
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
        Quaternion vectorQuaternion = new(vector.X, vector.Y, vector.Z, 0f);
        Quaternion conjugate = normalized.Conjugate();
        Quaternion rotated = normalized * vectorQuaternion * conjugate;
        return new Vector3(rotated.X, rotated.Y, rotated.Z);
    }

    public Matrix3x3 ToRotationMatrix()
    {
        Quaternion normalized = Normalized();
        float x = normalized.X;
        float y = normalized.Y;
        float z = normalized.Z;
        float w = normalized.W;

        float xSquared = x * x;
        float ySquared = y * y;
        float zSquared = z * z;
        float xy = x * y;
        float xz = x * z;
        float yz = y * z;
        float wx = w * x;
        float wy = w * y;
        float wz = w * z;

        return new Matrix3x3(
            1f - 2f * (ySquared + zSquared),
            2f * (xy - wz),
            2f * (xz + wy),
            2f * (xy + wz),
            1f - 2f * (xSquared + zSquared),
            2f * (yz - wx),
            2f * (xz - wy),
            2f * (yz + wx),
            1f - 2f * (xSquared + ySquared));
    }

    public Matrix4x4 ToRotationMatrix4x4()
    {
        Matrix3x3 rotation = ToRotationMatrix();
        return new Matrix4x4(
            rotation.M11, rotation.M12, rotation.M13, 0f,
            rotation.M21, rotation.M22, rotation.M23, 0f,
            rotation.M31, rotation.M32, rotation.M33, 0f,
            0f, 0f, 0f, 1f);
    }

    public EulerAngles ToEulerAngles()
    {
        Quaternion normalized = Normalized();

        float pitchSin = 2f * (normalized.W * normalized.X + normalized.Y * normalized.Z);
        float pitchCos = 1f - 2f * (normalized.X * normalized.X + normalized.Y * normalized.Y);
        float pitch = MathF.Atan2(pitchSin, pitchCos);

        float yawSin = 2f * (normalized.W * normalized.Y - normalized.Z * normalized.X);
        float yaw = MathF.Asin(Math.Clamp(yawSin, -1f, 1f));

        float rollSin = 2f * (normalized.W * normalized.Z + normalized.X * normalized.Y);
        float rollCos = 1f - 2f * (normalized.Y * normalized.Y + normalized.Z * normalized.Z);
        float roll = MathF.Atan2(rollSin, rollCos);

        return new EulerAngles(pitch, yaw, roll);
    }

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