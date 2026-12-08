using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Matrix4x4<TKind> : IEquatable<Matrix4x4<TKind>>
    where TKind : IQuantityKind
{
    public Quantity<TKind> M11 { get; }
    public Quantity<TKind> M12 { get; }
    public Quantity<TKind> M13 { get; }
    public Quantity<TKind> M14 { get; }
    public Quantity<TKind> M21 { get; }
    public Quantity<TKind> M22 { get; }
    public Quantity<TKind> M23 { get; }
    public Quantity<TKind> M24 { get; }
    public Quantity<TKind> M31 { get; }
    public Quantity<TKind> M32 { get; }
    public Quantity<TKind> M33 { get; }
    public Quantity<TKind> M34 { get; }
    public Quantity<TKind> M41 { get; }
    public Quantity<TKind> M42 { get; }
    public Quantity<TKind> M43 { get; }
    public Quantity<TKind> M44 { get; }

    public Matrix4x4(
        Quantity<TKind> m11, Quantity<TKind> m12, Quantity<TKind> m13, Quantity<TKind> m14,
        Quantity<TKind> m21, Quantity<TKind> m22, Quantity<TKind> m23, Quantity<TKind> m24,
        Quantity<TKind> m31, Quantity<TKind> m32, Quantity<TKind> m33, Quantity<TKind> m34,
        Quantity<TKind> m41, Quantity<TKind> m42, Quantity<TKind> m43, Quantity<TKind> m44)
    {
        M11 = m11; M12 = m12; M13 = m13; M14 = m14;
        M21 = m21; M22 = m22; M23 = m23; M24 = m24;
        M31 = m31; M32 = m32; M33 = m33; M34 = m34;
        M41 = m41; M42 = m42; M43 = m43; M44 = m44;
    }

    public static Matrix4x4<TKind> Identity(Unit<TKind> unit) => new(
        new(1d, unit), new(0d, unit), new(0d, unit), new(0d, unit),
        new(0d, unit), new(1d, unit), new(0d, unit), new(0d, unit),
        new(0d, unit), new(0d, unit), new(1d, unit), new(0d, unit),
        new(0d, unit), new(0d, unit), new(0d, unit), new(1d, unit));

    public static Matrix4x4<TKind> operator +(Matrix4x4<TKind> left, Matrix4x4<TKind> right) => new(
        left.M11 + right.M11, left.M12 + right.M12, left.M13 + right.M13, left.M14 + right.M14,
        left.M21 + right.M21, left.M22 + right.M22, left.M23 + right.M23, left.M24 + right.M24,
        left.M31 + right.M31, left.M32 + right.M32, left.M33 + right.M33, left.M34 + right.M34,
        left.M41 + right.M41, left.M42 + right.M42, left.M43 + right.M43, left.M44 + right.M44);

    public static Matrix4x4<TKind> operator -(Matrix4x4<TKind> left, Matrix4x4<TKind> right) => new(
        left.M11 - right.M11, left.M12 - right.M12, left.M13 - right.M13, left.M14 - right.M14,
        left.M21 - right.M21, left.M22 - right.M22, left.M23 - right.M23, left.M24 - right.M24,
        left.M31 - right.M31, left.M32 - right.M32, left.M33 - right.M33, left.M34 - right.M34,
        left.M41 - right.M41, left.M42 - right.M42, left.M43 - right.M43, left.M44 - right.M44);

    public static Matrix4x4<TKind> operator -(Matrix4x4<TKind> matrix) => new(
        -matrix.M11, -matrix.M12, -matrix.M13, -matrix.M14,
        -matrix.M21, -matrix.M22, -matrix.M23, -matrix.M24,
        -matrix.M31, -matrix.M32, -matrix.M33, -matrix.M34,
        -matrix.M41, -matrix.M42, -matrix.M43, -matrix.M44);

    public static Matrix4x4<TKind> operator *(Matrix4x4<TKind> matrix, double scalar) => new(
        matrix.M11 * scalar, matrix.M12 * scalar, matrix.M13 * scalar, matrix.M14 * scalar,
        matrix.M21 * scalar, matrix.M22 * scalar, matrix.M23 * scalar, matrix.M24 * scalar,
        matrix.M31 * scalar, matrix.M32 * scalar, matrix.M33 * scalar, matrix.M34 * scalar,
        matrix.M41 * scalar, matrix.M42 * scalar, matrix.M43 * scalar, matrix.M44 * scalar);

    public static Matrix4x4<TKind> operator *(double scalar, Matrix4x4<TKind> matrix) => matrix * scalar;

    public static Matrix4x4<TKind> operator /(Matrix4x4<TKind> matrix, double scalar)
    {
        if (scalar == 0d)
            throw new DivideByZeroException("Cannot divide by zero.");

        return new(
            matrix.M11 / scalar, matrix.M12 / scalar, matrix.M13 / scalar, matrix.M14 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar, matrix.M23 / scalar, matrix.M24 / scalar,
            matrix.M31 / scalar, matrix.M32 / scalar, matrix.M33 / scalar, matrix.M34 / scalar,
            matrix.M41 / scalar, matrix.M42 / scalar, matrix.M43 / scalar, matrix.M44 / scalar);
    }

    private double[,] ToArray() => new double[,]
    {
        { M11.SIValue, M12.SIValue, M13.SIValue, M14.SIValue },
        { M21.SIValue, M22.SIValue, M23.SIValue, M24.SIValue },
        { M31.SIValue, M32.SIValue, M33.SIValue, M34.SIValue },
        { M41.SIValue, M42.SIValue, M43.SIValue, M44.SIValue }
    };

    private Matrix4x4<TKind> FromArray(double[,] values) => new(
        Quantity<TKind>.FromSI(values[0, 0], M11.Unit),
        Quantity<TKind>.FromSI(values[0, 1], M12.Unit),
        Quantity<TKind>.FromSI(values[0, 2], M13.Unit),
        Quantity<TKind>.FromSI(values[0, 3], M14.Unit),
        Quantity<TKind>.FromSI(values[1, 0], M21.Unit),
        Quantity<TKind>.FromSI(values[1, 1], M22.Unit),
        Quantity<TKind>.FromSI(values[1, 2], M23.Unit),
        Quantity<TKind>.FromSI(values[1, 3], M24.Unit),
        Quantity<TKind>.FromSI(values[2, 0], M31.Unit),
        Quantity<TKind>.FromSI(values[2, 1], M32.Unit),
        Quantity<TKind>.FromSI(values[2, 2], M33.Unit),
        Quantity<TKind>.FromSI(values[2, 3], M34.Unit),
        Quantity<TKind>.FromSI(values[3, 0], M41.Unit),
        Quantity<TKind>.FromSI(values[3, 1], M42.Unit),
        Quantity<TKind>.FromSI(values[3, 2], M43.Unit),
        Quantity<TKind>.FromSI(values[3, 3], M44.Unit));

    public static Matrix4x4<TKind> operator *(Matrix4x4<TKind> left, Matrix4x4<TKind> right)
    {
        double[,] a = left.ToArray();
        double[,] b = right.ToArray();
        double[,] result = new double[4, 4];

        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
                for (int index = 0; index < 4; index++)
                    result[row, column] += a[row, index] * b[index, column];

        return left.FromArray(result);
    }

    public static Vector4<TKind> operator *(Matrix4x4<TKind> matrix, Vector4<TKind> vector)
    {
        return new(
            Quantity<TKind>.FromSI(matrix.M11.SIValue * vector.X.SIValue + matrix.M12.SIValue * vector.Y.SIValue + matrix.M13.SIValue * vector.Z.SIValue + matrix.M14.SIValue * vector.W.SIValue, vector.X.Unit),
            Quantity<TKind>.FromSI(matrix.M21.SIValue * vector.X.SIValue + matrix.M22.SIValue * vector.Y.SIValue + matrix.M23.SIValue * vector.Z.SIValue + matrix.M24.SIValue * vector.W.SIValue, vector.Y.Unit),
            Quantity<TKind>.FromSI(matrix.M31.SIValue * vector.X.SIValue + matrix.M32.SIValue * vector.Y.SIValue + matrix.M33.SIValue * vector.Z.SIValue + matrix.M34.SIValue * vector.W.SIValue, vector.Z.Unit),
            Quantity<TKind>.FromSI(matrix.M41.SIValue * vector.X.SIValue + matrix.M42.SIValue * vector.Y.SIValue + matrix.M43.SIValue * vector.Z.SIValue + matrix.M44.SIValue * vector.W.SIValue, vector.W.Unit));
    }

    public static bool operator ==(Matrix4x4<TKind> left, Matrix4x4<TKind> right) => left.Equals(right);
    public static bool operator !=(Matrix4x4<TKind> left, Matrix4x4<TKind> right) => !left.Equals(right);

    public override bool Equals(object? obj) => obj is Matrix4x4<TKind> other && Equals(other);

    public bool Equals(Matrix4x4<TKind> other)
    {
        return M11.Equals(other.M11) && M12.Equals(other.M12) && M13.Equals(other.M13) && M14.Equals(other.M14) &&
               M21.Equals(other.M21) && M22.Equals(other.M22) && M23.Equals(other.M23) && M24.Equals(other.M24) &&
               M31.Equals(other.M31) && M32.Equals(other.M32) && M33.Equals(other.M33) && M34.Equals(other.M34) &&
               M41.Equals(other.M41) && M42.Equals(other.M42) && M43.Equals(other.M43) && M44.Equals(other.M44);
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

    public override string ToString() =>
        $"Matrix4x4({M11}, {M12}, {M13}, {M14}, {M21}, {M22}, {M23}, {M24}, {M31}, {M32}, {M33}, {M34}, {M41}, {M42}, {M43}, {M44})";

    public Matrix4x4<TKind> Transpose() => new(
        M11, M21, M31, M41,
        M12, M22, M32, M42,
        M13, M23, M33, M43,
        M14, M24, M34, M44);
    public Matrix4x4<TKind> Transposed() => Transpose();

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
                    if (sourceColumn != column)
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

    public Matrix4x4<TKind> Inverse()
    {
        double[,] source = ToArray();
        double[,] augmented = new double[4, 8];
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
                augmented[row, column] = source[row, column];
            augmented[row, row + 4] = 1d;
        }

        for (int column = 0; column < 4; column++)
        {
            int pivotRow = column;
            double pivotMagnitude = Math.Abs(augmented[column, column]);
            for (int row = column + 1; row < 4; row++)
            {
                double candidate = Math.Abs(augmented[row, column]);
                if (candidate > pivotMagnitude)
                {
                    pivotMagnitude = candidate;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-6d)
                throw new InvalidOperationException("Matrix is singular and cannot be inverted.");

            if (pivotRow != column)
            {
                for (int item = 0; item < 8; item++)
                    (augmented[column, item], augmented[pivotRow, item]) =
                        (augmented[pivotRow, item], augmented[column, item]);
            }

            double pivot = augmented[column, column];
            for (int item = 0; item < 8; item++)
                augmented[column, item] /= pivot;

            for (int row = 0; row < 4; row++)
            {
                if (row == column)
                    continue;

                double factor = augmented[row, column];
                for (int item = 0; item < 8; item++)
                    augmented[row, item] -= factor * augmented[column, item];
            }
        }

        double[,] inverse = new double[4, 4];
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
                inverse[row, column] = augmented[row, column + 4];

        return FromArray(inverse);
    }
}

public static class Matrix4x4Operations
{
    public static Matrix4x4<TResult> Multiply<TScalar, TMatrix, TResult>(
        Quantity<TScalar> scalar,
        Matrix4x4<TMatrix> matrix,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TMatrix : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, matrix.M11, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M12, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M13, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M14, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M21, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M22, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M23, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M24, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M31, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M32, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M33, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M34, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M41, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M42, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M43, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M44, resultUnit));
    }

    public static Vector4<TResult> Multiply<TMatrix, TVector, TResult>(
        Matrix4x4<TMatrix> matrix,
        Vector4<TVector> vector,
        Unit<TResult> resultUnit)
        where TMatrix : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(matrix.M11, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M12, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M13, vector.Z, resultUnit)
                + QuantityOperations.Multiply(matrix.M14, vector.W, resultUnit),
            QuantityOperations.Multiply(matrix.M21, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M22, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M23, vector.Z, resultUnit)
                + QuantityOperations.Multiply(matrix.M24, vector.W, resultUnit),
            QuantityOperations.Multiply(matrix.M31, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M32, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M33, vector.Z, resultUnit)
                + QuantityOperations.Multiply(matrix.M34, vector.W, resultUnit),
            QuantityOperations.Multiply(matrix.M41, vector.X, resultUnit)
                + QuantityOperations.Multiply(matrix.M42, vector.Y, resultUnit)
                + QuantityOperations.Multiply(matrix.M43, vector.Z, resultUnit)
                + QuantityOperations.Multiply(matrix.M44, vector.W, resultUnit));
    }
}
