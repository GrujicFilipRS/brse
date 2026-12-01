using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class VectorTests
{
    [Fact]
    public void Vector2_supports_arithmetic_scalar_dot_and_geometry_operations()
    {
        Vector2 a = new(3d, 4d);
        Vector2 b = new(1d, 2d);

        AssertVector2(a + b, 4d, 6d);
        AssertVector2(a - b, 2d, 2d);
        AssertVector2(a * 2d, 6d, 8d);
        AssertVector2(2d * a, 6d, 8d);
        AssertVector2(a / 2d, 1.5d, 2d);
        Assert.Equal(11d, a.Dot(b), 5);
        Assert.Equal(25d, a.SquaredMagnitude(), 5);
        Assert.Equal(5d, a.Magnitude(), 5);

        AssertVector2(a.Normalized(), 0.6d, 0.8d);
        AssertVector2(Vector2.Projection(new(2d, 3d), new(1d, 0d)), 2d, 0d);
        AssertVector2(Vector2.Reflection(new(1d, -1d), new(0d, 1d)), 1d, 1d);
        Assert.Equal(5d, Vector2.Distance(new(0d, 0d), new(3d, 4d)), 5);
        Assert.Equal(Math.PI / 2d, Vector2.AngleBetween(new(1d, 0d), new(0d, 1d)), 5);
    }

    [Fact]
    public void Vector3_supports_arithmetic_cross_product_and_geometry_operations()
    {
        Vector3 a = new(3d, 4d, 5d);
        Vector3 b = new(1d, 2d, 3d);

        AssertVector3(a + b, 4d, 6d, 8d);
        AssertVector3(a - b, 2d, 2d, 2d);
        AssertVector3(a * 2d, 6d, 8d, 10d);
        AssertVector3(2d * a, 6d, 8d, 10d);
        AssertVector3(a / 2d, 1.5d, 2d, 2.5d);
        Assert.Equal(26d, a.Dot(b), 5);
        AssertVector3(Vector3.Cross(new(1d, 0d, 0d), new(0d, 1d, 0d)), 0d, 0d, 1d);
        Assert.Equal(50d, a.SquaredMagnitude(), 5);
        Assert.Equal(Math.Sqrt(50d), a.Magnitude(), 5);
        Assert.Equal(1d, a.Normalized().Magnitude(), 5);

        AssertVector3(Vector3.Projection(new(2d, 3d, 4d), new(1d, 0d, 0d)), 2d, 0d, 0d);
        AssertVector3(Vector3.Reflection(new(1d, -1d, 0d), new(0d, 1d, 0d)), 1d, 1d, 0d);
        Assert.Equal(5d, Vector3.Distance(new(0d, 0d, 0d), new(3d, 4d, 0d)), 5);
        Assert.Equal(Math.PI / 2d, Vector3.AngleBetween(new(1d, 0d, 0d), new(0d, 1d, 0d)), 5);
    }

    [Fact]
    public void Vector4_supports_arithmetic_dot_magnitude_and_geometry_operations()
    {
        Vector4 a = new(1d, 2d, 3d, 4d);
        Vector4 b = new(5d, 6d, 7d, 8d);

        AssertVector4(a + b, 6d, 8d, 10d, 12d);
        AssertVector4(a - b, -4d, -4d, -4d, -4d);
        AssertVector4(a * 2d, 2d, 4d, 6d, 8d);
        AssertVector4(2d * a, 2d, 4d, 6d, 8d);
        AssertVector4(a / 2d, 0.5d, 1d, 1.5d, 2d);
        Assert.Equal(70d, a.Dot(b), 5);
        Assert.Equal(30d, a.SquaredMagnitude(), 5);
        Assert.Equal(Math.Sqrt(30d), a.Magnitude(), 5);
        Assert.Equal(1d, a.Normalized().Magnitude(), 5);

        AssertVector4(Vector4.Projection(new(2d, 3d, 4d, 5d), new(1d, 0d, 0d, 0d)), 2d, 0d, 0d, 0d);
        AssertVector4(Vector4.Reflection(new(1d, -1d, 0d, 0d), new(0d, 1d, 0d, 0d)), 1d, 1d, 0d, 0d);
        Assert.Equal(5d, Vector4.Distance(new(0d, 0d, 0d, 0d), new(3d, 4d, 0d, 0d)), 5);
        Assert.Equal(0d, Vector4.AngleBetween(new(1d, 0d, 0d, 0d), new(2d, 0d, 0d, 0d)), 5);
    }

    [Fact]
    public void Zero_vectors_have_safe_normalization_projection_and_angle_behavior()
    {
        AssertVector2(new Vector2().Normalized(), 0d, 0d);
        AssertVector3(new Vector3().Normalized(), 0d, 0d, 0d);
        AssertVector4(new Vector4().Normalized(), 0d, 0d, 0d, 0d);

        Assert.Equal(0d, Vector2.AngleBetween(new(0d, 0d), new(1d, 0d)), 5);
        Assert.Equal(0d, Vector3.AngleBetween(new(0d, 0d, 0d), new(1d, 0d, 0d)), 5);
        Assert.Equal(0d, Vector4.AngleBetween(new(0d, 0d, 0d, 0d), new(1d, 0d, 0d, 0d)), 5);
    }

    [Fact]
    public void Vectors_support_equality_operators()
    {
        Assert.True(new Vector2(1d, 2d) == new Vector2(1d, 2d));
        Assert.True(new Vector2(1d, 2d) != new Vector2(1d, 3d));
        Assert.True(new Vector3(1d, 2d, 3d).Equals(new Vector3(1d, 2d, 3d)));
        Assert.True(new Vector4(1d, 2d, 3d, 4d) == new Vector4(1d, 2d, 3d, 4d));
    }

    [Fact]
    public void Vector_supports_n_dimensional_construction_and_string_conversion()
    {
        double[] values = [1d, 2d, 3d, 4d];
        Vector byDimension = new(4);
        Vector byValues = new(values);

        Assert.Equal(4, byDimension.N);
        Assert.Equal(new double[4], byDimension.Values);
        Assert.Equal(4, byValues.N);
        Assert.Equal(values, byValues.Values);
        Assert.Equal("Vector(1, 2, 3, 4)", byValues.ToString());
    }

    [Fact]
    public void Vector_supports_n_dimensional_arithmetic()
    {
        Vector a = new([1d, 2d, 3d]);
        Vector b = new([4d, 5d, 6d]);

        AssertVector(a + b, 5d, 7d, 9d);
        AssertVector(a - b, -3d, -3d, -3d);
        AssertVector(-a, -1d, -2d, -3d);
        AssertVector(a * 2d, 2d, 4d, 6d);
        AssertVector(2d * a, 2d, 4d, 6d);
        AssertVector(a / 2d, 0.5d, 1d, 1.5d);
    }

    [Fact]
    public void Vector_arithmetic_requires_matching_dimensions()
    {
        Vector threeDimensional = new([1d, 2d, 3d]);
        Vector twoDimensional = new([1d, 2d]);

        Assert.Throws<ArgumentException>(() => _ = threeDimensional + twoDimensional);
        Assert.Throws<ArgumentException>(() => _ = threeDimensional - twoDimensional);
    }

    [Fact]
    public void Vector_division_by_zero_is_rejected()
    {
        Vector vector = new([1d, 2d, 3d]);

        Assert.Throws<DivideByZeroException>(() => _ = vector / 0d);
    }

    [Fact]
    public void Vector_supports_equality_operators_equals_and_hash_codes()
    {
        Vector a = new([1d, 2d, 3d]);
        Vector equal = new([1d, 2d, 3d]);
        Vector differentValues = new([1d, 2d, 4d]);
        Vector differentDimension = new([1d, 2d, 3d, 4d]);

        Assert.True(a == equal);
        Assert.True(a.Equals(equal));
        Assert.True(a.Equals((object)equal));
        Assert.False(a == differentValues);
        Assert.False(a == differentDimension);
        Assert.True(a != differentValues);
        Assert.Equal(a.GetHashCode(), equal.GetHashCode());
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

    private static void AssertVector(Vector actual, params double[] expected)
    {
        Assert.Equal(expected.Length, actual.N);
        Assert.Equal(expected, actual.Values);
    }
}
