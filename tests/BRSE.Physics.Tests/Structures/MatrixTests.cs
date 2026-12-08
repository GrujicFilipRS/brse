using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Structures;

public class MatrixTests
{
    private static readonly Unit<Dimensionless> Unit =
        new("1", 1d);

    [Fact]
    public void Matrix2x2_supports_arithmetic_vector_transpose_determinant_and_inverse()
    {
        Matrix2x2<Dimensionless> a = new(
            Q(1), Q(2),
            Q(3), Q(4));
        Matrix2x2<Dimensionless> b = new(
            Q(5), Q(6),
            Q(7), Q(8));

        AssertMatrix2(a * b, 19, 22, 43, 50);
        AssertVector2(a * new Vector2<Dimensionless>(Q(2), Q(3)), 8, 18);
        AssertMatrix2(a.Transpose(), 1, 3, 2, 4);
        Assert.Equal(-2d, a.Determinant(), 5);
        AssertMatrix2(a * a.Inverse(), 1, 0, 0, 1);
        AssertMatrix2(Matrix2x2<Dimensionless>.Identity(Unit) * a, 1, 2, 3, 4);
        Assert.Throws<InvalidOperationException>(() =>
            new Matrix2x2<Dimensionless>(Q(1), Q(2), Q(2), Q(4)).Inverse());
    }

    [Fact]
    public void Matrix3x3_supports_vector_transpose_determinant_and_inverse()
    {
        Matrix3x3<Dimensionless> a = new(
            Q(1), Q(2), Q(3),
            Q(0), Q(1), Q(4),
            Q(5), Q(6), Q(0));

        AssertVector3(a * new Vector3<Dimensionless>(Q(2), Q(3), Q(4)), 20, 19, 28);
        AssertMatrix3(a.Transpose(),
            1, 0, 5,
            2, 1, 6,
            3, 4, 0);
        Assert.Equal(1d, a.Determinant(), 5);
        AssertMatrix3(a * a.Inverse(),
            1, 0, 0,
            0, 1, 0,
            0, 0, 1);
        Assert.Throws<InvalidOperationException>(() => new Matrix3x3<Dimensionless>(
            Q(1), Q(2), Q(3),
            Q(2), Q(4), Q(6),
            Q(1), Q(1), Q(1)).Inverse());
    }

    [Fact]
    public void Matrix4x4_supports_vector_transpose_determinant_and_inverse()
    {
        Matrix4x4<Dimensionless> a = new(
            Q(2), Q(0), Q(0), Q(0),
            Q(0), Q(3), Q(0), Q(0),
            Q(0), Q(0), Q(4), Q(0),
            Q(0), Q(0), Q(0), Q(5));

        AssertVector4(a * new Vector4<Dimensionless>(Q(1), Q(2), Q(3), Q(4)), 2, 6, 12, 20);
        Assert.Equal(120d, a.Determinant(), 5);
        AssertMatrix4(a.Transpose(),
            2, 0, 0, 0,
            0, 3, 0, 0,
            0, 0, 4, 0,
            0, 0, 0, 5);
        AssertMatrix4(a * a.Inverse(),
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1);
        Assert.Throws<InvalidOperationException>(() => new Matrix4x4<Dimensionless>(
            Q(1), Q(2), Q(3), Q(4),
            Q(2), Q(4), Q(6), Q(8),
            Q(0), Q(0), Q(1), Q(0),
            Q(0), Q(0), Q(0), Q(1)).Inverse());
    }

    [Fact]
    public void Matrix_operations_support_scaling_addition_subtraction_and_mixed_quantity_multiplication()
    {
        Matrix2x2<Dimensionless> a = new(Q(1), Q(2), Q(3), Q(4));
        Matrix2x2<Dimensionless> b = new(Q(4), Q(3), Q(2), Q(1));
        AssertMatrix2(a + b, 5, 5, 5, 5);
        AssertMatrix2(a - b, -3, -1, 1, 3);
        AssertMatrix2(a * 2d, 2, 4, 6, 8);
        AssertMatrix2(2d * a, 2, 4, 6, 8);
        AssertMatrix2(a / 2d, 0.5, 1, 1.5, 2);
        Assert.True(a == new Matrix2x2<Dimensionless>(Q(1), Q(2), Q(3), Q(4)));

        Quantity<Dimensionless> scalar = Q(2);
        Matrix2x2<Dimensionless> scaled =
            Matrix2x2Operations.Multiply(scalar, a, Unit);
        AssertMatrix2(scaled, 2, 4, 6, 8);
    }

    private static Quantity<Dimensionless> Q(double value) => new(value, Unit);

    private static void AssertMatrix2(Matrix2x2<Dimensionless> actual, double m11, double m12, double m21, double m22)
    {
        Assert.Equal(m11, actual.M11.Value, 5);
        Assert.Equal(m12, actual.M12.Value, 5);
        Assert.Equal(m21, actual.M21.Value, 5);
        Assert.Equal(m22, actual.M22.Value, 5);
    }

    private static void AssertMatrix3(
        Matrix3x3<Dimensionless> actual,
        double m11, double m12, double m13,
        double m21, double m22, double m23,
        double m31, double m32, double m33)
    {
        Assert.Equal(m11, actual.M11.Value, 5);
        Assert.Equal(m12, actual.M12.Value, 5);
        Assert.Equal(m13, actual.M13.Value, 5);
        Assert.Equal(m21, actual.M21.Value, 5);
        Assert.Equal(m22, actual.M22.Value, 5);
        Assert.Equal(m23, actual.M23.Value, 5);
        Assert.Equal(m31, actual.M31.Value, 5);
        Assert.Equal(m32, actual.M32.Value, 5);
        Assert.Equal(m33, actual.M33.Value, 5);
    }

    private static void AssertMatrix4(
        Matrix4x4<Dimensionless> actual,
        double m11, double m12, double m13, double m14,
        double m21, double m22, double m23, double m24,
        double m31, double m32, double m33, double m34,
        double m41, double m42, double m43, double m44)
    {
        Assert.Equal(m11, actual.M11.Value, 5);
        Assert.Equal(m12, actual.M12.Value, 5);
        Assert.Equal(m13, actual.M13.Value, 5);
        Assert.Equal(m14, actual.M14.Value, 5);
        Assert.Equal(m21, actual.M21.Value, 5);
        Assert.Equal(m22, actual.M22.Value, 5);
        Assert.Equal(m23, actual.M23.Value, 5);
        Assert.Equal(m24, actual.M24.Value, 5);
        Assert.Equal(m31, actual.M31.Value, 5);
        Assert.Equal(m32, actual.M32.Value, 5);
        Assert.Equal(m33, actual.M33.Value, 5);
        Assert.Equal(m34, actual.M34.Value, 5);
        Assert.Equal(m41, actual.M41.Value, 5);
        Assert.Equal(m42, actual.M42.Value, 5);
        Assert.Equal(m43, actual.M43.Value, 5);
        Assert.Equal(m44, actual.M44.Value, 5);
    }

    private static void AssertVector2(Vector2<Dimensionless> actual, double x, double y)
    {
        Assert.Equal(x, actual.X.Value, 5);
        Assert.Equal(y, actual.Y.Value, 5);
    }

    private static void AssertVector3(Vector3<Dimensionless> actual, double x, double y, double z)
    {
        Assert.Equal(x, actual.X.Value, 5);
        Assert.Equal(y, actual.Y.Value, 5);
        Assert.Equal(z, actual.Z.Value, 5);
    }

    private static void AssertVector4(Vector4<Dimensionless> actual, double x, double y, double z, double w)
    {
        Assert.Equal(x, actual.X.Value, 5);
        Assert.Equal(y, actual.Y.Value, 5);
        Assert.Equal(z, actual.Z.Value, 5);
        Assert.Equal(w, actual.W.Value, 5);
    }
}
