using System.Numerics;

namespace BRSE.Core.Structures;

public struct Matrix3x3 :
    IEquatable<Matrix3x3>,
    IAdditionOperators<Matrix3x3, Matrix3x3, Matrix3x3>,
    ISubtractionOperators<Matrix3x3, Matrix3x3, Matrix3x3>,
    IUnaryNegationOperators<Matrix3x3, Matrix3x3>,
    IMultiplyOperators<Matrix3x3, Matrix3x3, Matrix3x3>,
    IMultiplyOperators<Matrix3x3, double, Matrix3x3>,
    IDivisionOperators<Matrix3x3, double, Matrix3x3>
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

    public static Matrix3x3 operator +(Matrix3x3 a, Matrix3x3 b)
    {
        return new Matrix3x3(
            a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13,
            a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23,
            a.M31 + b.M31, a.M32 + b.M32, a.M33 + b.M33);
    }

    public static Matrix3x3 operator -(Matrix3x3 a, Matrix3x3 b)
    {
        return new Matrix3x3(
            a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13,
            a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23,
            a.M31 - b.M31, a.M32 - b.M32, a.M33 - b.M33);
    }

    public static Matrix3x3 operator -(Matrix3x3 matrix)
    {
        return new Matrix3x3(
            -matrix.M11, -matrix.M12, -matrix.M13,
            -matrix.M21, -matrix.M22, -matrix.M23,
            -matrix.M31, -matrix.M32, -matrix.M33);
    }

    public static Matrix3x3 operator *(Matrix3x3 matrix, double scalar)
    {
        return new Matrix3x3(
            matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar,
            matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar,
            matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);
    }

    public static Matrix3x3 operator *(double scalar, Matrix3x3 matrix)
    {
        return matrix * scalar;
    }

    public static Matrix3x3 operator /(Matrix3x3 matrix, double scalar)
    {
        return new Matrix3x3(
            matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar,
            matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar);
    }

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

    public static bool operator ==(Matrix3x3 a, Matrix3x3 b)
    {
        return
            a.M11 == b.M11 && a.M12 == b.M12 && a.M13 == b.M13 &&
            a.M21 == b.M21 && a.M22 == b.M22 && a.M23 == b.M23 &&
            a.M31 == b.M31 && a.M32 == b.M32 && a.M33 == b.M33;
    }

    public static bool operator !=(Matrix3x3 a, Matrix3x3 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Matrix3x3 other && this == other;
    }

    public bool Equals(Matrix3x3 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(M11); hash.Add(M12); hash.Add(M13);
        hash.Add(M21); hash.Add(M22); hash.Add(M23);
        hash.Add(M31); hash.Add(M32); hash.Add(M33);
        return hash.ToHashCode();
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