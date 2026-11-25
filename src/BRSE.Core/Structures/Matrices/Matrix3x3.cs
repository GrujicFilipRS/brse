namespace BRSE.Core.Structures;

public struct Matrix3x3
{
    public double M11;
    public double M12;
    public double M13;
    public double M21;
    public double M22;
    public double M23;
    public double M31;
    public double M32;
    public double M33;

    public Matrix3x3(
        double m11, double m12, double m13,
        double m21, double m22, double m23,
        double m31, double m32, double m33)
    {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M31 = m31;
        M32 = m32;
        M33 = m33;
    }

    public override string ToString()
    {
        return $"Matrix3x3({M11}, {M12}, {M13}, {M21}, {M22}, {M23}, {M31}, {M32}, {M33})";
    }

    public static Matrix3x3 Identity => new(
        1d, 0d, 0d,
        0d, 1d, 0d,
        0d, 0d, 1d);

    public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
    {
        return new Matrix3x3(
            a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31,
            a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32,
            a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33,
            a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31,
            a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32,
            a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33,
            a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31,
            a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32,
            a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33);
    }

    public static Vector3 operator *(Matrix3x3 matrix, Vector3 vector)
    {
        return new Vector3(
            matrix.M11 * vector.X + matrix.M12 * vector.Y + matrix.M13 * vector.Z,
            matrix.M21 * vector.X + matrix.M22 * vector.Y + matrix.M23 * vector.Z,
            matrix.M31 * vector.X + matrix.M32 * vector.Y + matrix.M33 * vector.Z);
    }

    public static Vector3 operator *(Vector3 vector, Matrix3x3 matrix)
    {
        return new Vector3(
            vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31,
            vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32,
            vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33);
    }

    public static Matrix3x3 Multiply(Matrix3x3 a, Matrix3x3 b)
    {
        return a * b;
    }

    public Matrix3x3 Multiply(Matrix3x3 other)
    {
        return this * other;
    }

    public Vector3 Multiply(Vector3 vector)
    {
        return this * vector;
    }

    public static Vector3 Multiply(Matrix3x3 matrix, Vector3 vector)
    {
        return matrix * vector;
    }

    public Matrix3x3 Transpose()
    {
        return new Matrix3x3(
            M11, M21, M31,
            M12, M22, M32,
            M13, M23, M33);
    }

    public Matrix3x3 Transposed()
    {
        return Transpose();
    }

    public double Determinant()
    {
        return
            M11 * (M22 * M33 - M23 * M32)
            - M12 * (M21 * M33 - M23 * M31)
            + M13 * (M21 * M32 - M22 * M31);
    }

    public Matrix3x3 Inverse()
    {
        double determinant = Determinant();
        if (Math.Abs(determinant) < 1e-6d)
        {
            throw new InvalidOperationException("Matrix is singular and cannot be inverted.");
        }

        double inverseDeterminant = 1d / determinant;
        return new Matrix3x3(
            (M22 * M33 - M23 * M32) * inverseDeterminant,
            (M13 * M32 - M12 * M33) * inverseDeterminant,
            (M12 * M23 - M13 * M22) * inverseDeterminant,
            (M23 * M31 - M21 * M33) * inverseDeterminant,
            (M11 * M33 - M13 * M31) * inverseDeterminant,
            (M13 * M21 - M11 * M23) * inverseDeterminant,
            (M21 * M32 - M22 * M31) * inverseDeterminant,
            (M12 * M31 - M11 * M32) * inverseDeterminant,
            (M11 * M22 - M12 * M21) * inverseDeterminant);
    }
}