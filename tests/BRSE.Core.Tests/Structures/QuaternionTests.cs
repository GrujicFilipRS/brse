using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class QuaternionTests
{
    [Fact]
    public void Identity_has_no_rotation()
    {
        Assert.Equal(0d, Quaternion.Identity.X);
        Assert.Equal(0d, Quaternion.Identity.Y);
        Assert.Equal(0d, Quaternion.Identity.Z);
        Assert.Equal(1d, Quaternion.Identity.W);
        Assert.True(Quaternion.Identity.IsIdentity());
        Assert.True(Quaternion.IsIdentity(Quaternion.Identity));
    }

    [Fact]
    public void Length_and_length_squared_are_calculated()
    {
        Quaternion quaternion = new(1d, 2d, 2d, 2d);

        Assert.Equal(13d, quaternion.LengthSquared, 5);
        Assert.Equal(Math.Sqrt(13d), quaternion.Length, 5);
    }

    [Fact]
    public void Normalized_returns_a_unit_quaternion()
    {
        Quaternion quaternion = new(1d, 2d, 2d, 2d);
        Quaternion normalized = quaternion.Normalized();

        Assert.Equal(1d, normalized.Length, 5);
        Assert.True(normalized.IsNormalized());
        Assert.True(Quaternion.IsNormalized(normalized));
        Assert.False(new Quaternion(1d, 2d, 2d, 2d).IsNormalized());
    }

    [Fact]
    public void Zero_quaternion_normalizes_to_zero()
    {
        Quaternion normalized = new Quaternion().Normalized();

        Assert.Equal(0d, normalized.Length);
        Assert.Equal(0d, normalized.X);
        Assert.Equal(0d, normalized.Y);
        Assert.Equal(0d, normalized.Z);
        Assert.Equal(0d, normalized.W);
    }

    [Fact]
    public void Conjugate_negates_the_vector_part()
    {
        Quaternion quaternion = new(1d, 2d, 3d, 4d);
        Quaternion conjugate = quaternion.Conjugate();

        Assert.Equal(-1d, conjugate.X);
        Assert.Equal(-2d, conjugate.Y);
        Assert.Equal(-3d, conjugate.Z);
        Assert.Equal(4d, conjugate.W);
    }

    [Fact]
    public void Inverse_returns_the_reciprocal_quaternion()
    {
        Quaternion quaternion = new(1d, 2d, 2d, 2d);
        Quaternion inverse = quaternion.Inverse();

        Assert.Equal(-1d / 13d, inverse.X, 5);
        Assert.Equal(-2d / 13d, inverse.Y, 5);
        Assert.Equal(-2d / 13d, inverse.Z, 5);
        Assert.Equal(2d / 13d, inverse.W, 5);
    }

    [Fact]
    public void Zero_quaternion_cannot_be_inverted()
    {
        Assert.Throws<InvalidOperationException>(() => new Quaternion().Inverse());
    }

    [Fact]
    public void Dot_calculates_the_scalar_product()
    {
        Quaternion a = new(1d, 2d, 3d, 4d);
        Quaternion b = new(5d, 6d, 7d, 8d);

        Assert.Equal(70d, a.Dot(b), 5);
        Assert.Equal(70d, Quaternion.Dot(a, b), 5);
    }

    [Fact]
    public void IsIdentity_accepts_small_tolerances()
    {
        Quaternion almostIdentity = new(1e-7d, -1e-7d, 0d, 1d - 1e-7d);

        Assert.True(almostIdentity.IsIdentity());
        Assert.False(new Quaternion(0d, 0d, 0d, 0.9d).IsIdentity());
    }

    [Fact]
    public void Arithmetic_operators_add_subtract_and_multiply_quaternions()
    {
        Quaternion a = new(1d, 2d, 3d, 4d);
        Quaternion b = new(5d, 6d, 7d, 8d);

        Assert.Equal(new Quaternion(6d, 8d, 10d, 12d), a + b);
        Assert.Equal(new Quaternion(-4d, -4d, -4d, -4d), a - b);
        Assert.Equal(new Quaternion(24d, 48d, 48d, -6d), a * b);

        Assert.Equal(a + b, Quaternion.Add(a, b));
        Assert.Equal(a - b, Quaternion.Subtract(a, b));
        Assert.Equal(a * b, Quaternion.Multiply(a, b));
    }

    [Fact]
    public void Scalar_operators_multiply_and_divide_all_components()
    {
        Quaternion quaternion = new(2d, 4d, 6d, 8d);

        Assert.Equal(new Quaternion(4d, 8d, 12d, 16d), quaternion * 2d);
        Assert.Equal(new Quaternion(4d, 8d, 12d, 16d), 2d * quaternion);
        Assert.Equal(new Quaternion(1d, 2d, 3d, 4d), quaternion / 2d);
        Assert.Equal(quaternion * 2d, Quaternion.Multiply(quaternion, 2d));
        Assert.Equal(quaternion / 2d, Quaternion.Divide(quaternion, 2d));
    }

    [Fact]
    public void Equality_operators_compare_all_components()
    {
        Quaternion a = new(1d, 2d, 3d, 4d);
        Quaternion b = new(1d, 2d, 3d, 4d);
        Quaternion c = new(1d, 2d, 3d, 5d);

        Assert.True(a == b);
        Assert.False(a != b);
        Assert.True(a != c);
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void FromAxisAngle_creates_rotation_and_rotates_vector()
    {
        Quaternion rotation = Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d);
        Vector3 result = rotation.RotateVector(new Vector3(1d, 0d, 0d));

        Assert.Equal(0d, result.X, 5);
        Assert.Equal(1d, result.Y, 5);
        Assert.Equal(0d, result.Z, 5);
        Assert.Equal(Math.Sqrt(0.5d), rotation.W, 5);
        Assert.Equal(Math.Sqrt(0.5d), rotation.Z, 5);
    }

    [Fact]
    public void Euler_conversion_round_trip_preserves_rotation()
    {
        EulerAngles angles = new(0.2d, -0.4d, 0.6d);
        Quaternion quaternion = Quaternion.FromEulerAngles(angles);
        EulerAngles result = quaternion.ToEulerAngles();

        Assert.Equal(angles.Pitch, result.Pitch, 5);
        Assert.Equal(angles.Yaw, result.Yaw, 5);
        Assert.Equal(angles.Roll, result.Roll, 5);
    }

    [Fact]
    public void Matrix_conversion_round_trip_preserves_rotation()
    {
        Quaternion original = Quaternion.FromAxisAngle(new Vector3(0d, 1d, 0d), Math.PI / 3d);

        Matrix3x3 matrix = original.ToRotationMatrix();
        Quaternion result = Quaternion.FromRotationMatrix(matrix);
        Vector3 originalResult = original.RotateVector(new Vector3(1d, 2d, 3d));
        Vector3 matrixResult = result.RotateVector(new Vector3(1d, 2d, 3d));

        Assert.Equal(originalResult.X, matrixResult.X, 5);
        Assert.Equal(originalResult.Y, matrixResult.Y, 5);
        Assert.Equal(originalResult.Z, matrixResult.Z, 5);
        Assert.Equal(1d, matrix.Determinant(), 5);
    }

    [Fact]
    public void Matrix4x4_conversion_matches_matrix3x3_rotation()
    {
        Quaternion quaternion = Quaternion.FromAxisAngle(new Vector3(1d, 0d, 0d), 0.7d);
        Matrix4x4 matrix4 = quaternion.ToRotationMatrix4x4();
        Quaternion result = Quaternion.FromRotationMatrix(matrix4);

        Vector3 source = new(1d, 2d, 3d);
        Vector3 expected = quaternion.RotateVector(source);
        Vector3 actual = result.RotateVector(source);

        Assert.Equal(expected.X, actual.X, 5);
        Assert.Equal(expected.Y, actual.Y, 5);
        Assert.Equal(expected.Z, actual.Z, 5);
        Assert.Equal(1d, matrix4.M44);
    }

    [Fact]
    public void LookRotation_orients_forward_axis()
    {
        Quaternion rotation = Quaternion.LookRotation(new Vector3(0d, 0d, 1d), new Vector3(0d, 1d, 0d));
        Vector3 forward = rotation.RotateVector(new Vector3(0d, 0d, 1d));

        Assert.Equal(0d, forward.X, 5);
        Assert.Equal(0d, forward.Y, 5);
        Assert.Equal(1d, forward.Z, 5);
    }

    [Fact]
    public void LookRotation_rejects_zero_and_parallel_vectors()
    {
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(), new Vector3(0d, 1d, 0d)));
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(0d, 0d, 1d), new Vector3()));
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(0d, 0d, 1d), new Vector3(0d, 0d, 2d)));
    }
}
