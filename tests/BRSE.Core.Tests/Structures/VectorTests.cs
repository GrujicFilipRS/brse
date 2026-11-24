using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class VectorTests
{
    [Fact]
    public void Vector2_supports_arithmetic_scalar_dot_and_geometry_operations()
    {
        Vector2 a = new(3f, 4f);
        Vector2 b = new(1f, 2f);

        AssertVector2(a + b, 4f, 6f);
        AssertVector2(a - b, 2f, 2f);
        AssertVector2(a * 2f, 6f, 8f);
        AssertVector2(2f * a, 6f, 8f);
        AssertVector2(a / 2f, 1.5f, 2f);
        Assert.Equal(11f, a.Dot(b), 5);
        Assert.Equal(25f, a.SquaredMagnitude(), 5);
        Assert.Equal(5f, a.Magnitude(), 5);

        AssertVector2(a.Normalized(), 0.6f, 0.8f);
        AssertVector2(Vector2.Projection(new(2f, 3f), new(1f, 0f)), 2f, 0f);
        AssertVector2(Vector2.Reflection(new(1f, -1f), new(0f, 1f)), 1f, 1f);
        Assert.Equal(5f, Vector2.Distance(new(0f, 0f), new(3f, 4f)), 5);
        Assert.Equal(MathF.PI / 2f, Vector2.AngleBetween(new(1f, 0f), new(0f, 1f)), 5);
    }

    [Fact]
    public void Vector3_supports_arithmetic_cross_product_and_geometry_operations()
    {
        Vector3 a = new(3f, 4f, 5f);
        Vector3 b = new(1f, 2f, 3f);

        AssertVector3(a + b, 4f, 6f, 8f);
        AssertVector3(a - b, 2f, 2f, 2f);
        AssertVector3(a * 2f, 6f, 8f, 10f);
        AssertVector3(2f * a, 6f, 8f, 10f);
        AssertVector3(a / 2f, 1.5f, 2f, 2.5f);
        Assert.Equal(26f, a.Dot(b), 5);
        AssertVector3(Vector3.Cross(new(1f, 0f, 0f), new(0f, 1f, 0f)), 0f, 0f, 1f);
        Assert.Equal(50f, a.SquaredMagnitude(), 5);
        Assert.Equal(MathF.Sqrt(50f), a.Magnitude(), 5);
        Assert.Equal(1f, a.Normalized().Magnitude(), 5);

        AssertVector3(Vector3.Projection(new(2f, 3f, 4f), new(1f, 0f, 0f)), 2f, 0f, 0f);
        AssertVector3(Vector3.Reflection(new(1f, -1f, 0f), new(0f, 1f, 0f)), 1f, 1f, 0f);
        Assert.Equal(5f, Vector3.Distance(new(0f, 0f, 0f), new(3f, 4f, 0f)), 5);
        Assert.Equal(MathF.PI / 2f, Vector3.AngleBetween(new(1f, 0f, 0f), new(0f, 1f, 0f)), 5);
    }

    [Fact]
    public void Vector4_supports_arithmetic_dot_magnitude_and_geometry_operations()
    {
        Vector4 a = new(1f, 2f, 3f, 4f);
        Vector4 b = new(5f, 6f, 7f, 8f);

        AssertVector4(a + b, 6f, 8f, 10f, 12f);
        AssertVector4(a - b, -4f, -4f, -4f, -4f);
        AssertVector4(a * 2f, 2f, 4f, 6f, 8f);
        AssertVector4(2f * a, 2f, 4f, 6f, 8f);
        AssertVector4(a / 2f, 0.5f, 1f, 1.5f, 2f);
        Assert.Equal(70f, a.Dot(b), 5);
        Assert.Equal(30f, a.SquaredMagnitude(), 5);
        Assert.Equal(MathF.Sqrt(30f), a.Magnitude(), 5);
        Assert.Equal(1f, a.Normalized().Magnitude(), 5);

        AssertVector4(Vector4.Projection(new(2f, 3f, 4f, 5f), new(1f, 0f, 0f, 0f)), 2f, 0f, 0f, 0f);
        AssertVector4(Vector4.Reflection(new(1f, -1f, 0f, 0f), new(0f, 1f, 0f, 0f)), 1f, 1f, 0f, 0f);
        Assert.Equal(5f, Vector4.Distance(new(0f, 0f, 0f, 0f), new(3f, 4f, 0f, 0f)), 5);
        Assert.Equal(0f, Vector4.AngleBetween(new(1f, 0f, 0f, 0f), new(2f, 0f, 0f, 0f)), 5);
    }

    [Fact]
    public void Zero_vectors_have_safe_normalization_projection_and_angle_behavior()
    {
        AssertVector2(new Vector2().Normalized(), 0f, 0f);
        AssertVector3(new Vector3().Normalized(), 0f, 0f, 0f);
        AssertVector4(new Vector4().Normalized(), 0f, 0f, 0f, 0f);

        Assert.Equal(0f, Vector2.AngleBetween(new(0f, 0f), new(1f, 0f)), 5);
        Assert.Equal(0f, Vector3.AngleBetween(new(0f, 0f, 0f), new(1f, 0f, 0f)), 5);
        Assert.Equal(0f, Vector4.AngleBetween(new(0f, 0f, 0f, 0f), new(1f, 0f, 0f, 0f)), 5);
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
