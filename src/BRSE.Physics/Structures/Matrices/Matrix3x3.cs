using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Matrix3x3<TKind> : IEquatable<Matrix3x3<TKind>>
    where TKind : IQuantityKind
{
    public Quantity<TKind> M11 { get; }
    public Quantity<TKind> M12 { get; }
    public Quantity<TKind> M13 { get; }
    public Quantity<TKind> M21 { get; }
    public Quantity<TKind> M22 { get; }
    public Quantity<TKind> M23 { get; }
    public Quantity<TKind> M31 { get; }
    public Quantity<TKind> M32 { get; }
    public Quantity<TKind> M33 { get; }

    public Matrix3x3(
        Quantity<TKind> m11, Quantity<TKind> m12, Quantity<TKind> m13,
        Quantity<TKind> m21, Quantity<TKind> m22, Quantity<TKind> m23,
        Quantity<TKind> m31, Quantity<TKind> m32, Quantity<TKind> m33)
    {
        M11 = m11; M12 = m12; M13 = m13;
        M21 = m21; M22 = m22; M23 = m23;
        M31 = m31; M32 = m32; M33 = m33;
    }

    public static Matrix3x3<TKind> Identity(Unit<TKind> unit) => new(
        new(1d, unit), new(0d, unit), new(0d, unit),
        new(0d, unit), new(1d, unit), new(0d, unit),
        new(0d, unit), new(0d, unit), new(1d, unit));

    public static Matrix3x3<TKind> operator +(Matrix3x3<TKind> left, Matrix3x3<TKind> right) => new(
        left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13,
        left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23,
        left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33);

    public static Matrix3x3<TKind> operator -(Matrix3x3<TKind> left, Matrix3x3<TKind> right) => new(
        left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13,
        left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23,
        left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33);

    public static Matrix3x3<TKind> operator -(Matrix3x3<TKind> matrix) => new(
        -matrix.M11, -matrix.M12, -matrix.M13,
        -matrix.M21, -matrix.M22, -matrix.M23,
        -matrix.M31, -matrix.M32, -matrix.M33);

    public static Matrix3x3<TKind> operator *(Matrix3x3<TKind> matrix, double scalar) => new(
        matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar,
        matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar,
        matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar);

    public static Matrix3x3<TKind> operator *(double scalar, Matrix3x3<TKind> matrix) => matrix * scalar;

    public static Matrix3x3<TKind> operator /(Matrix3x3<TKind> matrix, double scalar)
    {
        if (scalar == 0d)
            throw new DivideByZeroException("Cannot divide by zero.");

        return new(
            matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar,
            matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar);
    }

    public static Matrix3x3<TKind> operator *(Matrix3x3<TKind> left, Matrix3x3<TKind> right)
    {
        double From(int leftRow, int rightColumn) => leftRow switch
        {
            1 => rightColumn switch
            {
                1 => left.M11.SIValue * right.M11.SIValue + left.M12.SIValue * right.M21.SIValue + left.M13.SIValue * right.M31.SIValue,
                2 => left.M11.SIValue * right.M12.SIValue + left.M12.SIValue * right.M22.SIValue + left.M13.SIValue * right.M32.SIValue,
                _ => left.M11.SIValue * right.M13.SIValue + left.M12.SIValue * right.M23.SIValue + left.M13.SIValue * right.M33.SIValue
            },
            2 => rightColumn switch
            {
                1 => left.M21.SIValue * right.M11.SIValue + left.M22.SIValue * right.M21.SIValue + left.M23.SIValue * right.M31.SIValue,
                2 => left.M21.SIValue * right.M12.SIValue + left.M22.SIValue * right.M22.SIValue + left.M23.SIValue * right.M32.SIValue,
                _ => left.M21.SIValue * right.M13.SIValue + left.M22.SIValue * right.M23.SIValue + left.M23.SIValue * right.M33.SIValue
            },
            _ => rightColumn switch
            {
                1 => left.M31.SIValue * right.M11.SIValue + left.M32.SIValue * right.M21.SIValue + left.M33.SIValue * right.M31.SIValue,
                2 => left.M31.SIValue * right.M12.SIValue + left.M32.SIValue * right.M22.SIValue + left.M33.SIValue * right.M32.SIValue,
                _ => left.M31.SIValue * right.M13.SIValue + left.M32.SIValue * right.M23.SIValue + left.M33.SIValue * right.M33.SIValue
            }
        };

        return new(
            Quantity<TKind>.FromSI(From(1, 1), left.M11.Unit),
            Quantity<TKind>.FromSI(From(1, 2), left.M11.Unit),
            Quantity<TKind>.FromSI(From(1, 3), left.M11.Unit),
            Quantity<TKind>.FromSI(From(2, 1), left.M11.Unit),
            Quantity<TKind>.FromSI(From(2, 2), left.M11.Unit),
            Quantity<TKind>.FromSI(From(2, 3), left.M11.Unit),
            Quantity<TKind>.FromSI(From(3, 1), left.M11.Unit),
            Quantity<TKind>.FromSI(From(3, 2), left.M11.Unit),
            Quantity<TKind>.FromSI(From(3, 3), left.M11.Unit));
    }

    public static Vector3<TKind> operator *(Matrix3x3<TKind> matrix, Vector3<TKind> vector)
    {
        double x = matrix.M11.SIValue * vector.X.SIValue + matrix.M12.SIValue * vector.Y.SIValue + matrix.M13.SIValue * vector.Z.SIValue;
        double y = matrix.M21.SIValue * vector.X.SIValue + matrix.M22.SIValue * vector.Y.SIValue + matrix.M23.SIValue * vector.Z.SIValue;
        double z = matrix.M31.SIValue * vector.X.SIValue + matrix.M32.SIValue * vector.Y.SIValue + matrix.M33.SIValue * vector.Z.SIValue;
        return new(
            Quantity<TKind>.FromSI(x, vector.X.Unit),
            Quantity<TKind>.FromSI(y, vector.Y.Unit),
            Quantity<TKind>.FromSI(z, vector.Z.Unit));
    }

    public static bool operator ==(Matrix3x3<TKind> left, Matrix3x3<TKind> right) => left.Equals(right);
    public static bool operator !=(Matrix3x3<TKind> left, Matrix3x3<TKind> right) => !left.Equals(right);

    public override bool Equals(object? obj) => obj is Matrix3x3<TKind> other && Equals(other);

    public bool Equals(Matrix3x3<TKind> other) =>
        M11.Equals(other.M11) && M12.Equals(other.M12) && M13.Equals(other.M13) &&
        M21.Equals(other.M21) && M22.Equals(other.M22) && M23.Equals(other.M23) &&
        M31.Equals(other.M31) && M32.Equals(other.M32) && M33.Equals(other.M33);

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(M11); hash.Add(M12); hash.Add(M13);
        hash.Add(M21); hash.Add(M22); hash.Add(M23);
        hash.Add(M31); hash.Add(M32); hash.Add(M33);
        return hash.ToHashCode();
    }

    public override string ToString() =>
        $"Matrix3x3({M11}, {M12}, {M13}, {M21}, {M22}, {M23}, {M31}, {M32}, {M33})";

    public Matrix3x3<TKind> Transpose() => new(
        M11, M21, M31,
        M12, M22, M32,
        M13, M23, M33);
    public Matrix3x3<TKind> Transposed() => Transpose();

    public double Determinant() =>
        M11.SIValue * (M22.SIValue * M33.SIValue - M23.SIValue * M32.SIValue)
        - M12.SIValue * (M21.SIValue * M33.SIValue - M23.SIValue * M31.SIValue)
        + M13.SIValue * (M21.SIValue * M32.SIValue - M22.SIValue * M31.SIValue);

    public Matrix3x3<TKind> Inverse()
    {
        double det = Determinant();
        if (Math.Abs(det) < 1e-6d)
            throw new InvalidOperationException("Matrix is singular and cannot be inverted.");

        double inv = 1d / det;
        return new(
            Quantity<TKind>.FromSI((M22.SIValue * M33.SIValue - M23.SIValue * M32.SIValue) * inv, M11.Unit),
            Quantity<TKind>.FromSI((M13.SIValue * M32.SIValue - M12.SIValue * M33.SIValue) * inv, M12.Unit),
            Quantity<TKind>.FromSI((M12.SIValue * M23.SIValue - M13.SIValue * M22.SIValue) * inv, M13.Unit),
            Quantity<TKind>.FromSI((M23.SIValue * M31.SIValue - M21.SIValue * M33.SIValue) * inv, M21.Unit),
            Quantity<TKind>.FromSI((M11.SIValue * M33.SIValue - M13.SIValue * M31.SIValue) * inv, M22.Unit),
            Quantity<TKind>.FromSI((M13.SIValue * M21.SIValue - M11.SIValue * M23.SIValue) * inv, M23.Unit),
            Quantity<TKind>.FromSI((M21.SIValue * M32.SIValue - M22.SIValue * M31.SIValue) * inv, M31.Unit),
            Quantity<TKind>.FromSI((M12.SIValue * M31.SIValue - M11.SIValue * M32.SIValue) * inv, M32.Unit),
            Quantity<TKind>.FromSI((M11.SIValue * M22.SIValue - M12.SIValue * M21.SIValue) * inv, M33.Unit));
    }
}

public static class Matrix3x3Operations
{
    public static Matrix3x3<TResult> Multiply<TScalar, TMatrix, TResult>(
        Quantity<TScalar> scalar,
        Matrix3x3<TMatrix> matrix,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TMatrix : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, matrix.M11, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M12, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M13, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M21, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M22, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M23, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M31, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M32, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M33, resultUnit));
    }

    public static Vector3<TResult> Multiply<TMatrix, TVector, TResult>(
        Matrix3x3<TMatrix> matrix,
        Vector3<TVector> vector,
        Unit<TResult> resultUnit)
        where TMatrix : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(matrix.M11, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M12, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M13, vector.Z, resultUnit),
            QuantityOperations.Multiply(matrix.M21, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M22, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M23, vector.Z, resultUnit),
            QuantityOperations.Multiply(matrix.M31, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M32, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M33, vector.Z, resultUnit));
    }
}
