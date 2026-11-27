using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class MatrixTests
{
    [Fact]
    public void Matrix2x2_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix2x2 a = new(1d, 2d, 3d, 4d);
        Matrix2x2 b = new(5d, 6d, 7d, 8d);

        Matrix2x2 product = a * b;
        AssertMatrix2(product, 19d, 22d, 43d, 50d);
        AssertVector2(a * new Vector2(2d, 3d), 8d, 18d);
        AssertMatrix2(a.Transpose(), 1d, 3d, 2d, 4d);
        Assert.Equal(-2d, a.Determinant(), 5);

        Matrix2x2 inverse = a.Inverse();
        AssertMatrix2(a * inverse, 1d, 0d, 0d, 1d);
        AssertMatrix2(Matrix2x2.Identity * a, 1d, 2d, 3d, 4d);
        Assert.Throws<InvalidOperationException>(() => new Matrix2x2(1d, 2d, 2d, 4d).Inverse());
    }

    [Fact]
    public void Matrix3x3_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix3x3 a = new(
            1d, 2d, 3d,
            0d, 1d, 4d,
            5d, 6d, 0d);

        AssertVector3(a * new Vector3(2d, 3d, 4d), 20d, 19d, 28d);
        AssertMatrix3(a.Transpose(),
            1d, 0d, 5d,
            2d, 1d, 6d,
            3d, 4d, 0d);
        Assert.Equal(1d, a.Determinant(), 5);

        Matrix3x3 inverse = a.Inverse();
        AssertMatrix3(a * inverse,
            1d, 0d, 0d,
            0d, 1d, 0d,
            0d, 0d, 1d);

        Matrix3x3 identityProduct = Matrix3x3.Identity * a;
        AssertMatrix3(identityProduct,
            1d, 2d, 3d,
            0d, 1d, 4d,
            5d, 6d, 0d);
        Assert.Throws<InvalidOperationException>(() => new Matrix3x3(
            1d, 2d, 3d,
            2d, 4d, 6d,
            1d, 1d, 1d).Inverse());
    }

    [Fact]
    public void Matrix4x4_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix4x4 a = new(
            2d, 0d, 0d, 0d,
            0d, 3d, 0d, 0d,
            0d, 0d, 4d, 0d,
            0d, 0d, 0d, 5d);

        AssertVector4(a * new Vector4(1d, 2d, 3d, 4d), 2d, 6d, 12d, 20d);
        AssertMatrix4(a.Transpose(),
            2d, 0d, 0d, 0d,
            0d, 3d, 0d, 0d,
            0d, 0d, 4d, 0d,
            0d, 0d, 0d, 5d);
        Assert.Equal(120d, a.Determinant(), 5);

        Matrix4x4 inverse = a.Inverse();
        AssertMatrix4(a * inverse,
            1d, 0d, 0d, 0d,
            0d, 1d, 0d, 0d,
            0d, 0d, 1d, 0d,
            0d, 0d, 0d, 1d);
        AssertMatrix4(Matrix4x4.Identity * a,
            2d, 0d, 0d, 0d,
            0d, 3d, 0d, 0d,
            0d, 0d, 4d, 0d,
            0d, 0d, 0d, 5d);
        Assert.Throws<InvalidOperationException>(() => new Matrix4x4(
            1d, 2d, 3d, 4d,
            2d, 4d, 6d, 8d,
            0d, 0d, 1d, 0d,
            0d, 0d, 0d, 1d).Inverse());
    }

    [Fact]
    public void Matrices_support_addition_subtraction_scaling_and_equality()
    {
        Matrix2x2 a = new(1d, 2d, 3d, 4d);
        Matrix2x2 b = new(4d, 3d, 2d, 1d);

        AssertMatrix2(a + b, 5d, 5d, 5d, 5d);
        AssertMatrix2(a - b, -3d, -1d, 1d, 3d);
        AssertMatrix2(a * 2d, 2d, 4d, 6d, 8d);
        AssertMatrix2(2d * a, 2d, 4d, 6d, 8d);
        AssertMatrix2(a / 2d, 0.5d, 1d, 1.5d, 2d);
        Assert.True(a == new Matrix2x2(1d, 2d, 3d, 4d));
        Assert.True(a != b);
        Assert.True(a.Equals((object)new Matrix2x2(1d, 2d, 3d, 4d)));
    }

    private static void AssertMatrix2(Matrix2x2 actual, double m11, double m12, double m21, double m22)
    {
        Assert.Equal(m11, actual.M11, 5);
        Assert.Equal(m12, actual.M12, 5);
        Assert.Equal(m21, actual.M21, 5);
        Assert.Equal(m22, actual.M22, 5);
    }

    private static void AssertMatrix3(
        Matrix3x3 actual,
        double m11, double m12, double m13,
        double m21, double m22, double m23,
        double m31, double m32, double m33)
    {
        Assert.Equal(m11, actual.M11, 5);
        Assert.Equal(m12, actual.M12, 5);
        Assert.Equal(m13, actual.M13, 5);
        Assert.Equal(m21, actual.M21, 5);
        Assert.Equal(m22, actual.M22, 5);
        Assert.Equal(m23, actual.M23, 5);
        Assert.Equal(m31, actual.M31, 5);
        Assert.Equal(m32, actual.M32, 5);
        Assert.Equal(m33, actual.M33, 5);
    }

    private static void AssertMatrix4(
        Matrix4x4 actual,
        double m11, double m12, double m13, double m14,
        double m21, double m22, double m23, double m24,
        double m31, double m32, double m33, double m34,
        double m41, double m42, double m43, double m44)
    {
        Assert.Equal(m11, actual.M11, 5);
        Assert.Equal(m12, actual.M12, 5);
        Assert.Equal(m13, actual.M13, 5);
        Assert.Equal(m14, actual.M14, 5);
        Assert.Equal(m21, actual.M21, 5);
        Assert.Equal(m22, actual.M22, 5);
        Assert.Equal(m23, actual.M23, 5);
        Assert.Equal(m24, actual.M24, 5);
        Assert.Equal(m31, actual.M31, 5);
        Assert.Equal(m32, actual.M32, 5);
        Assert.Equal(m33, actual.M33, 5);
        Assert.Equal(m34, actual.M34, 5);
        Assert.Equal(m41, actual.M41, 5);
        Assert.Equal(m42, actual.M42, 5);
        Assert.Equal(m43, actual.M43, 5);
        Assert.Equal(m44, actual.M44, 5);
    }

    private static void AssertVector2(Vector2 actual, double x, double y)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
    }

    private static void AssertVector3(Vector3 actual, double x, double y, double z)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
        Assert.Equal(z, actual.Z, 5);
    }

    private static void AssertVector4(Vector4 actual, double x, double y, double z, double w)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
        Assert.Equal(z, actual.Z, 5);
        Assert.Equal(w, actual.W, 5);
    }
}
