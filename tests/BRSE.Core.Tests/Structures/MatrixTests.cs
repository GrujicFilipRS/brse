using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class MatrixTests
{
    [Fact]
    public void Matrix2x2_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix2x2 a = new(1f, 2f, 3f, 4f);
        Matrix2x2 b = new(5f, 6f, 7f, 8f);

        Matrix2x2 product = a * b;
        AssertMatrix2(product, 19f, 22f, 43f, 50f);
        AssertVector2(a * new Vector2(2f, 3f), 8f, 18f);
        AssertMatrix2(a.Transpose(), 1f, 3f, 2f, 4f);
        Assert.Equal(-2f, a.Determinant(), 5);

        Matrix2x2 inverse = a.Inverse();
        AssertMatrix2(a * inverse, 1f, 0f, 0f, 1f);
        AssertMatrix2(Matrix2x2.Identity * a, 1f, 2f, 3f, 4f);
        Assert.Throws<InvalidOperationException>(() => new Matrix2x2(1f, 2f, 2f, 4f).Inverse());
    }

    [Fact]
    public void Matrix3x3_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix3x3 a = new(
            1f, 2f, 3f,
            0f, 1f, 4f,
            5f, 6f, 0f);

        AssertVector3(a * new Vector3(2f, 3f, 4f), 20f, 19f, 28f);
        AssertMatrix3(a.Transpose(),
            1f, 0f, 5f,
            2f, 1f, 6f,
            3f, 4f, 0f);
        Assert.Equal(1f, a.Determinant(), 5);

        Matrix3x3 inverse = a.Inverse();
        AssertMatrix3(a * inverse,
            1f, 0f, 0f,
            0f, 1f, 0f,
            0f, 0f, 1f);

        Matrix3x3 identityProduct = Matrix3x3.Identity * a;
        AssertMatrix3(identityProduct,
            1f, 2f, 3f,
            0f, 1f, 4f,
            5f, 6f, 0f);
        Assert.Throws<InvalidOperationException>(() => new Matrix3x3(
            1f, 2f, 3f,
            2f, 4f, 6f,
            1f, 1f, 1f).Inverse());
    }

    [Fact]
    public void Matrix4x4_supports_multiplication_vector_multiplication_transpose_determinant_and_inverse()
    {
        Matrix4x4 a = new(
            2f, 0f, 0f, 0f,
            0f, 3f, 0f, 0f,
            0f, 0f, 4f, 0f,
            0f, 0f, 0f, 5f);

        AssertVector4(a * new Vector4(1f, 2f, 3f, 4f), 2f, 6f, 12f, 20f);
        AssertMatrix4(a.Transpose(),
            2f, 0f, 0f, 0f,
            0f, 3f, 0f, 0f,
            0f, 0f, 4f, 0f,
            0f, 0f, 0f, 5f);
        Assert.Equal(120f, a.Determinant(), 5);

        Matrix4x4 inverse = a.Inverse();
        AssertMatrix4(a * inverse,
            1f, 0f, 0f, 0f,
            0f, 1f, 0f, 0f,
            0f, 0f, 1f, 0f,
            0f, 0f, 0f, 1f);
        AssertMatrix4(Matrix4x4.Identity * a,
            2f, 0f, 0f, 0f,
            0f, 3f, 0f, 0f,
            0f, 0f, 4f, 0f,
            0f, 0f, 0f, 5f);
        Assert.Throws<InvalidOperationException>(() => new Matrix4x4(
            1f, 2f, 3f, 4f,
            2f, 4f, 6f, 8f,
            0f, 0f, 1f, 0f,
            0f, 0f, 0f, 1f).Inverse());
    }

    private static void AssertMatrix2(Matrix2x2 actual, float m11, float m12, float m21, float m22)
    {
        Assert.Equal(m11, actual.M11, 5);
        Assert.Equal(m12, actual.M12, 5);
        Assert.Equal(m21, actual.M21, 5);
        Assert.Equal(m22, actual.M22, 5);
    }

    private static void AssertMatrix3(
        Matrix3x3 actual,
        float m11, float m12, float m13,
        float m21, float m22, float m23,
        float m31, float m32, float m33)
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
        float m11, float m12, float m13, float m14,
        float m21, float m22, float m23, float m24,
        float m31, float m32, float m33, float m34,
        float m41, float m42, float m43, float m44)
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

    private static void AssertVector2(Vector2 actual, float x, float y)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
    }

    private static void AssertVector3(Vector3 actual, float x, float y, float z)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
        Assert.Equal(z, actual.Z, 5);
    }

    private static void AssertVector4(Vector4 actual, float x, float y, float z, float w)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
        Assert.Equal(z, actual.Z, 5);
        Assert.Equal(w, actual.W, 5);
    }
}
