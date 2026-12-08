using BRSE.Physics.Units;

namespace BRSE.Physics.Structures;

public readonly struct Matrix2x2<TKind> : IEquatable<Matrix2x2<TKind>>
    where TKind : IQuantityKind
{
    public Quantity<TKind> M11 { get; }
    public Quantity<TKind> M12 { get; }
    public Quantity<TKind> M21 { get; }
    public Quantity<TKind> M22 { get; }

    public Matrix2x2(
        Quantity<TKind> m11,
        Quantity<TKind> m12,
        Quantity<TKind> m21,
        Quantity<TKind> m22)
    {
        M11 = m11;
        M12 = m12;
        M21 = m21;
        M22 = m22;
    }

    public static Matrix2x2<TKind> Identity(Unit<TKind> unit) => new(
        new(1d, unit), new(0d, unit),
        new(0d, unit), new(1d, unit));

    public static Matrix2x2<TKind> operator +(Matrix2x2<TKind> left, Matrix2x2<TKind> right) => new(
        left.M11 + right.M11, left.M12 + right.M12,
        left.M21 + right.M21, left.M22 + right.M22);

    public static Matrix2x2<TKind> operator -(Matrix2x2<TKind> left, Matrix2x2<TKind> right) => new(
        left.M11 - right.M11, left.M12 - right.M12,
        left.M21 - right.M21, left.M22 - right.M22);

    public static Matrix2x2<TKind> operator -(Matrix2x2<TKind> matrix) => new(
        -matrix.M11, -matrix.M12,
        -matrix.M21, -matrix.M22);

    public static Matrix2x2<TKind> operator *(Matrix2x2<TKind> matrix, double scalar) => new(
        matrix.M11 * scalar, matrix.M12 * scalar,
        matrix.M21 * scalar, matrix.M22 * scalar);

    public static Matrix2x2<TKind> operator *(double scalar, Matrix2x2<TKind> matrix) => matrix * scalar;

    public static Matrix2x2<TKind> operator /(Matrix2x2<TKind> matrix, double scalar)
    {
        if (scalar == 0d)
            throw new DivideByZeroException("Cannot divide by zero.");

        return new(
            matrix.M11 / scalar, matrix.M12 / scalar,
            matrix.M21 / scalar, matrix.M22 / scalar);
    }

    public static Matrix2x2<TKind> operator *(Matrix2x2<TKind> left, Matrix2x2<TKind> right)
    {
        double m11 = left.M11.SIValue * right.M11.SIValue + left.M12.SIValue * right.M21.SIValue;
        double m12 = left.M11.SIValue * right.M12.SIValue + left.M12.SIValue * right.M22.SIValue;
        double m21 = left.M21.SIValue * right.M11.SIValue + left.M22.SIValue * right.M21.SIValue;
        double m22 = left.M21.SIValue * right.M12.SIValue + left.M22.SIValue * right.M22.SIValue;

        return new(
            Quantity<TKind>.FromSI(m11, left.M11.Unit),
            Quantity<TKind>.FromSI(m12, left.M11.Unit),
            Quantity<TKind>.FromSI(m21, left.M11.Unit),
            Quantity<TKind>.FromSI(m22, left.M11.Unit));
    }

    public static Vector2<TKind> operator *(Matrix2x2<TKind> matrix, Vector2<TKind> vector)
    {
        double x = matrix.M11.SIValue * vector.X.SIValue + matrix.M12.SIValue * vector.Y.SIValue;
        double y = matrix.M21.SIValue * vector.X.SIValue + matrix.M22.SIValue * vector.Y.SIValue;
        return new(
            Quantity<TKind>.FromSI(x, vector.X.Unit),
            Quantity<TKind>.FromSI(y, vector.Y.Unit));
    }

    public static bool operator ==(Matrix2x2<TKind> left, Matrix2x2<TKind> right) => left.Equals(right);
    public static bool operator !=(Matrix2x2<TKind> left, Matrix2x2<TKind> right) => !left.Equals(right);

    public override bool Equals(object? obj) => obj is Matrix2x2<TKind> other && Equals(other);

    public bool Equals(Matrix2x2<TKind> other) =>
        M11.Equals(other.M11) && M12.Equals(other.M12) &&
        M21.Equals(other.M21) && M22.Equals(other.M22);

    public override int GetHashCode() => HashCode.Combine(M11, M12, M21, M22);

    public override string ToString() => $"Matrix2x2({M11}, {M12}, {M21}, {M22})";

    public Matrix2x2<TKind> Transpose() => new(M11, M21, M12, M22);
    public Matrix2x2<TKind> Transposed() => Transpose();

    public double Determinant() =>
        M11.SIValue * M22.SIValue - M12.SIValue * M21.SIValue;

    public Matrix2x2<TKind> Inverse()
    {
        double determinant = Determinant();
        if (Math.Abs(determinant) < 1e-6d)
            throw new InvalidOperationException("Matrix is singular and cannot be inverted.");

        double inverseDeterminant = 1d / determinant;
        return new(
            Quantity<TKind>.FromSI(M22.SIValue * inverseDeterminant, M22.Unit),
            Quantity<TKind>.FromSI(-M12.SIValue * inverseDeterminant, M12.Unit),
            Quantity<TKind>.FromSI(-M21.SIValue * inverseDeterminant, M21.Unit),
            Quantity<TKind>.FromSI(M11.SIValue * inverseDeterminant, M11.Unit));
    }
}

public static class Matrix2x2Operations
{
    public static Matrix2x2<TResult> Multiply<TScalar, TMatrix, TResult>(
        Quantity<TScalar> scalar,
        Matrix2x2<TMatrix> matrix,
        Unit<TResult> resultUnit)
        where TScalar : IQuantityKind
        where TMatrix : IQuantityKind
        where TResult : IQuantityKind
    {
        return new(
            QuantityOperations.Multiply(scalar, matrix.M11, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M12, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M21, resultUnit),
            QuantityOperations.Multiply(scalar, matrix.M22, resultUnit));
    }

    public static Vector2<TResult> Multiply<TMatrix, TVector, TResult>(
        Matrix2x2<TMatrix> matrix,
        Vector2<TVector> vector,
        Unit<TResult> resultUnit)
        where TMatrix : IQuantityKind
        where TVector : IQuantityKind
        where TResult : IQuantityKind
    {
        Quantity<TResult> x1 = QuantityOperations.Multiply(matrix.M11, vector.X, resultUnit);
        Quantity<TResult> x2 = QuantityOperations.Multiply(matrix.M12, vector.Y, resultUnit);
        Quantity<TResult> y1 = QuantityOperations.Multiply(matrix.M21, vector.X, resultUnit);
        Quantity<TResult> y2 = QuantityOperations.Multiply(matrix.M22, vector.Y, resultUnit);
        return new(x1 + x2, y1 + y2);
    }
}
