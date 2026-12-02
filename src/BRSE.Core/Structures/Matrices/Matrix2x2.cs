using System.Numerics;

namespace BRSE.Core.Structures;

public struct Matrix2x2 :
    IEquatable<Matrix2x2>,
    IAdditionOperators<Matrix2x2, Matrix2x2, Matrix2x2>,
    ISubtractionOperators<Matrix2x2, Matrix2x2, Matrix2x2>,
    IUnaryNegationOperators<Matrix2x2, Matrix2x2>,
    IMultiplyOperators<Matrix2x2, Matrix2x2, Matrix2x2>,
    IMultiplyOperators<Matrix2x2, double, Matrix2x2>,
    IDivisionOperators<Matrix2x2, double, Matrix2x2>
{
    public double M11;
    public double M12;
    public double M21;
    public double M22;

    public Matrix2x2(double m11, double m12, double m21, double m22)
    {
        M11 = m11;
        M12 = m12;
        M21 = m21;
        M22 = m22;
    }

    public override string ToString()
    {
        return $"Matrix2x2({M11}, {M12}, {M21}, {M22})";
    }

    public static Matrix2x2 Identity => new(1d, 0d, 0d, 1d);

    public static Matrix2x2 operator +(Matrix2x2 a, Matrix2x2 b)
    {
        return new Matrix2x2(
            a.M11 + b.M11, a.M12 + b.M12,
            a.M21 + b.M21, a.M22 + b.M22);
    }

    public static Matrix2x2 operator -(Matrix2x2 a, Matrix2x2 b)
    {
        return new Matrix2x2(
            a.M11 - b.M11, a.M12 - b.M12,
            a.M21 - b.M21, a.M22 - b.M22);
    }

    public static Matrix2x2 operator -(Matrix2x2 matrix)
    {
        return new Matrix2x2(-matrix.M11, -matrix.M12, -matrix.M21, -matrix.M22);
    }

    public static Matrix2x2 operator *(Matrix2x2 matrix, double scalar)
    {
        return new Matrix2x2(
            matrix.M11 * scalar, matrix.M12 * scalar,
            matrix.M21 * scalar, matrix.M22 * scalar);
    }

    public static Matrix2x2 operator *(double scalar, Matrix2x2 matrix)
    {
        return matrix * scalar;
    }

    public static Matrix2x2 operator /(Matrix2x2 matrix, double scalar)
    {
        return new Matrix2x2(
            matrix.M11 / scalar, matrix.M12 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar);
    }

    public static Matrix2x2 operator *(Matrix2x2 a, Matrix2x2 b)
    {
        return new Matrix2x2(
            a.M11 * b.M11 + a.M12 * b.M21,
            a.M11 * b.M12 + a.M12 * b.M22,
            a.M21 * b.M11 + a.M22 * b.M21,
            a.M21 * b.M12 + a.M22 * b.M22);
    }

    public static Vector2 operator *(Matrix2x2 matrix, Vector2 vector)
    {
        return new Vector2(
            matrix.M11 * vector.X + matrix.M12 * vector.Y,
            matrix.M21 * vector.X + matrix.M22 * vector.Y);
    }

    public static Vector2 operator *(Vector2 vector, Matrix2x2 matrix)
    {
        return new Vector2(
            vector.X * matrix.M11 + vector.Y * matrix.M21,
            vector.X * matrix.M12 + vector.Y * matrix.M22);
    }

    public static Matrix2x2 Multiply(Matrix2x2 a, Matrix2x2 b)
    {
        return a * b;
    }

    public Matrix2x2 Multiply(Matrix2x2 other)
    {
        return this * other;
    }

    public Vector2 Multiply(Vector2 vector)
    {
        return this * vector;
    }

    public static Vector2 Multiply(Matrix2x2 matrix, Vector2 vector)
    {
        return matrix * vector;
    }

    public static bool operator ==(Matrix2x2 a, Matrix2x2 b)
    {
        return
            a.M11 == b.M11 && a.M12 == b.M12 &&
            a.M21 == b.M21 && a.M22 == b.M22;
    }

    public static bool operator !=(Matrix2x2 a, Matrix2x2 b)
    {
        return !(a == b);
    }

    public override bool Equals(object? obj)
    {
        return obj is Matrix2x2 other && this == other;
    }

    public bool Equals(Matrix2x2 other)
    {
        return this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(M11, M12, M21, M22);
    }

    public Matrix2x2 Transpose()
    {
        return new Matrix2x2(M11, M21, M12, M22);
    }

    public Matrix2x2 Transposed()
    {
        return Transpose();
    }

    public double Determinant()
    {
        return M11 * M22 - M12 * M21;
    }

    public Matrix2x2 Inverse()
    {
        double determinant = Determinant();
        if (Math.Abs(determinant) < 1e-6d)
        {
            throw new InvalidOperationException("Matrix is singular and cannot be inverted.");
        }

        double inverseDeterminant = 1d / determinant;
        return new Matrix2x2(
            M22 * inverseDeterminant,
            -M12 * inverseDeterminant,
            -M21 * inverseDeterminant,
            M11 * inverseDeterminant);
    }
}