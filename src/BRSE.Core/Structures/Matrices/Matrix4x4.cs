using System.Numerics;

namespace BRSE.Core.Structures;

public struct Matrix4x4 :
    IEquatable<Matrix4x4>,
    IAdditionOperators<Matrix4x4, Matrix4x4, Matrix4x4>,
    ISubtractionOperators<Matrix4x4, Matrix4x4, Matrix4x4>,
    IUnaryNegationOperators<Matrix4x4, Matrix4x4>,
    IMultiplyOperators<Matrix4x4, Matrix4x4, Matrix4x4>,
    IMultiplyOperators<Matrix4x4, double, Matrix4x4>,
    IDivisionOperators<Matrix4x4, double, Matrix4x4>
{
    public double M11;
    public double M12;
    public double M13;
    public double M14;
    public double M21;
    public double M22;
    public double M23;
    public double M24;
    public double M31;
    public double M32;
    public double M33;
    public double M34;
    public double M41;
    public double M42;
    public double M43;
    public double M44;

    public Matrix4x4(
        double m11, double m12, double m13, double m14,
        double m21, double m22, double m23, double m24,
        double m31, double m32, double m33, double m34,
        double m41, double m42, double m43, double m44)
    {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M14 = m14;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M24 = m24;
        M31 = m31;
        M32 = m32;
        M33 = m33;
        M34 = m34;
        M41 = m41;
        M42 = m42;
        M43 = m43;
        M44 = m44;
    }

    public override string ToString()
    {
        return $"Matrix4x4({M11}, {M12}, {M13}, {M14}, {M21}, {M22}, {M23}, {M24}, {M31}, {M32}, {M33}, {M34}, {M41}, {M42}, {M43}, {M44})";
    }

    public static Matrix4x4 Identity => new(
        1d, 0d, 0d, 0d,
        0d, 1d, 0d, 0d,
        0d, 0d, 1d, 0d,
        0d, 0d, 0d, 1d);

    public static Matrix4x4 operator +(Matrix4x4 a, Matrix4x4 b)
    {
        return new Matrix4x4(
            a.M11 + b.M11, a.M12 + b.M12, a.M13 + b.M13, a.M14 + b.M14,
            a.M21 + b.M21, a.M22 + b.M22, a.M23 + b.M23, a.M24 + b.M24,
            a.M31 + b.M31, a.M32 + b.M32, a.M33 + b.M33, a.M34 + b.M34,
            a.M41 + b.M41, a.M42 + b.M42, a.M43 + b.M43, a.M44 + b.M44);
    }

    public static Matrix4x4 operator -(Matrix4x4 a, Matrix4x4 b)
    {
        return new Matrix4x4(
            a.M11 - b.M11, a.M12 - b.M12, a.M13 - b.M13, a.M14 - b.M14,
            a.M21 - b.M21, a.M22 - b.M22, a.M23 - b.M23, a.M24 - b.M24,
            a.M31 - b.M31, a.M32 - b.M32, a.M33 - b.M33, a.M34 - b.M34,
            a.M41 - b.M41, a.M42 - b.M42, a.M43 - b.M43, a.M44 - b.M44);
    }

    public static Matrix4x4 operator -(Matrix4x4 matrix)
    {
        return new Matrix4x4(
            -matrix.M11, -matrix.M12, -matrix.M13, -matrix.M14,
            -matrix.M21, -matrix.M22, -matrix.M23, -matrix.M24,
            -matrix.M31, -matrix.M32, -matrix.M33, -matrix.M34,
            -matrix.M41, -matrix.M42, -matrix.M43, -matrix.M44);
    }

    public static Matrix4x4 operator *(Matrix4x4 matrix, double scalar)
    {
        return new Matrix4x4(
            matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M14 * scalar,
            matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M24 * scalar,
            matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar, matrix.M34 * scalar,
            matrix.M41 * scalar, matrix.M42 * scalar, matrix.M43 * scalar, matrix.M44 * scalar);
    }

    public static Matrix4x4 operator *(double scalar, Matrix4x4 matrix)
    {
        return matrix * scalar;
    }

    public static Matrix4x4 operator /(Matrix4x4 matrix, double scalar)
    {
        return new Matrix4x4(
            matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar, matrix.M14 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar, matrix.M24 / scalar,
            matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar, matrix.M34 / scalar,
            matrix.M41 / scalar, matrix.M42 / scalar, matrix.M43 / scalar, matrix.M44 / scalar);
    }

    public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
    {
        return new Matrix4x4(
            a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
            a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
            a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
            a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,
            a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
            a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
            a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
            a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,
            a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
            a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
            a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
            a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,
            a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
            a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
            a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
            a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44);
    }

    public static Vector4 operator *(Matrix4x4 matrix, Vector4 vector)
    {
        return new Vector4(
            matrix.M11 * vector.X + matrix.M12 * vector.Y + matrix.M13 * vector.Z + matrix.M14 * vector.W,
            matrix.M21 * vector.X + matrix.M22 * vector.Y + matrix.M23 * vector.Z + matrix.M24 * vector.W,
            matrix.M31 * vector.X + matrix.M32 * vector.Y + matrix.M33 * vector.Z + matrix.M34 * vector.W,
            matrix.M41 * vector.X + matrix.M42 * vector.Y + matrix.M43 * vector.Z + matrix.M44 * vector.W);
    }

    public static Vector4 operator *(Vector4 vector, Matrix4x4 matrix)
    {
        return new Vector4(
            vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31 + vector.W * matrix.M41,
            vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32 + vector.W * matrix.M42,
            vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33 + vector.W * matrix.M43,
            vector.X * matrix.M14 + vector.Y * matrix.M24 + vector.Z * matrix.M34 + vector.W * matrix.M44);
    }

    public static Matrix4x4 Multiply(Matrix4x4 a, Matrix4x4 b)
    {
        return a * b;
    }

    public Matrix4x4 Multiply(Matrix4x4 other)
    {
        return this * other;
    }

    public Vector4 Multiply(Vector4 vector)
    {
        return this * vector;
    }

    public static Vector4 Multiply(Matrix4x4 matrix, Vector4 vector)
    {
        return matrix * vector;
    }

    public static bool operator ==(Matrix4x4 a, Matrix4x4 b)
    {
        return
            a.M11 == b.M11 && a.M12 == b.M12 && a.M13 == b.M13 && a.M14 == b.M14 &&
            a.M21 == b.M21 && a.M22 == b.M22 && a.M23 == b.M23 && a.M24 == b.M24 &&
            a.M31 == b.M31 && a.M32 == b.M32 && a.M33 == b.M33 && a.M34 == b.M34 &&
            a.M41 == b.M41 && a.M42 == b.M42 && a.M43 == b.M43 && a.M44 == b.M44;
    }

    public static bool operator !=(Matrix4x4 a, Matrix4x4 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Matrix4x4 other && this == other;
    }

    public bool Equals(Matrix4x4 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(M11); hash.Add(M12); hash.Add(M13); hash.Add(M14);
        hash.Add(M21); hash.Add(M22); hash.Add(M23); hash.Add(M24);
        hash.Add(M31); hash.Add(M32); hash.Add(M33); hash.Add(M34);
        hash.Add(M41); hash.Add(M42); hash.Add(M43); hash.Add(M44);
        return hash.ToHashCode();
    }

    public Matrix4x4 Transpose()
    {
        return new Matrix4x4(
            M11, M21, M31, M41,
            M12, M22, M32, M42,
            M13, M23, M33, M43,
            M14, M24, M34, M44);
    }

    public Matrix4x4 Transposed()
    {
        return Transpose();
    }

    private double[,] ToArray()
    {
        return new double[,]
        {
            { M11, M12, M13, M14 },
            { M21, M22, M23, M24 },
            { M31, M32, M33, M34 },
            { M41, M42, M43, M44 }
        };
    }

    private static Matrix4x4 FromArray(double[,] values)
    {
        return new Matrix4x4(
            values[0, 0], values[0, 1], values[0, 2], values[0, 3],
            values[1, 0], values[1, 1], values[1, 2], values[1, 3],
            values[2, 0], values[2, 1], values[2, 2], values[2, 3],
            values[3, 0], values[3, 1], values[3, 2], values[3, 3]);
    }

    public double Determinant()
    {
        double[,] a = ToArray();
        double determinant = 0d;

        for (int column = 0; column < 4; column++)
        {
            double[,] minor = new double[3, 3];
            for (int row = 1; row < 4; row++)
            {
                int minorColumn = 0;
                for (int sourceColumn = 0; sourceColumn < 4; sourceColumn++)
                {
                    if (sourceColumn == column)
                    {
                        continue;
                    }

                    minor[row - 1, minorColumn++] = a[row, sourceColumn];
                }
            }

            double cofactor =
                minor[0, 0] * (minor[1, 1] * minor[2, 2] - minor[1, 2] * minor[2, 1])
                - minor[0, 1] * (minor[1, 0] * minor[2, 2] - minor[1, 2] * minor[2, 0])
                + minor[0, 2] * (minor[1, 0] * minor[2, 1] - minor[1, 1] * minor[2, 0]);
            determinant += (column % 2 == 0 ? 1d : -1d) * a[0, column] * cofactor;
        }

        return determinant;
    }

    public Matrix4x4 Inverse()
    {
        double[,] augmented = new double[4, 8];
        double[,] source = ToArray();

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                augmented[row, column] = source[row, column];
            }
            augmented[row, row + 4] = 1d;
        }

        for (int column = 0; column < 4; column++)
        {
            int pivotRow = column;
            double pivotMagnitude = Math.Abs(augmented[column, column]);
            for (int row = column + 1; row < 4; row++)
            {
                double candidateMagnitude = Math.Abs(augmented[row, column]);
                if (candidateMagnitude > pivotMagnitude)
                {
                    pivotMagnitude = candidateMagnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-6d)
            {
                throw new InvalidOperationException("Matrix is singular and cannot be inverted.");
            }

            if (pivotRow != column)
            {
                for (int item = 0; item < 8; item++)
                {
                    (augmented[column, item], augmented[pivotRow, item]) =
                        (augmented[pivotRow, item], augmented[column, item]);
                }
            }

            double pivot = augmented[column, column];
            for (int item = 0; item < 8; item++)
            {
                augmented[column, item] /= pivot;
            }

            for (int row = 0; row < 4; row++)
            {
                if (row == column)
                {
                    continue;
                }

                double factor = augmented[row, column];
                for (int item = 0; item < 8; item++)
                {
                    augmented[row, item] -= factor * augmented[column, item];
                }
            }
        }

        double[,] inverse = new double[4, 4];
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                inverse[row, column] = augmented[row, column + 4];
            }
        }

        return FromArray(inverse);
    }
}