using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class QuaternionTests
{
    [Fact]
    public void Identity_has_no_rotation()
    {
        Assert.Equal(0f, Quaternion.Identity.X);
        Assert.Equal(0f, Quaternion.Identity.Y);
        Assert.Equal(0f, Quaternion.Identity.Z);
        Assert.Equal(1f, Quaternion.Identity.W);
        Assert.True(Quaternion.Identity.IsIdentity());
        Assert.True(Quaternion.IsIdentity(Quaternion.Identity));
    }

    [Fact]
    public void Length_and_length_squared_are_calculated()
    {
        Quaternion quaternion = new(1f, 2f, 2f, 2f);

        Assert.Equal(13f, quaternion.LengthSquared, 5);
        Assert.Equal(MathF.Sqrt(13f), quaternion.Length, 5);
    }

    [Fact]
    public void Normalized_returns_a_unit_quaternion()
    {
        Quaternion quaternion = new(1f, 2f, 2f, 2f);
        Quaternion normalized = quaternion.Normalized();

        Assert.Equal(1f, normalized.Length, 5);
        Assert.True(normalized.IsNormalized());
        Assert.True(Quaternion.IsNormalized(normalized));
        Assert.False(new Quaternion(1f, 2f, 2f, 2f).IsNormalized());
    }

    [Fact]
    public void Zero_quaternion_normalizes_to_zero()
    {
        Quaternion normalized = new Quaternion().Normalized();

        Assert.Equal(0f, normalized.Length);
        Assert.Equal(0f, normalized.X);
        Assert.Equal(0f, normalized.Y);
        Assert.Equal(0f, normalized.Z);
        Assert.Equal(0f, normalized.W);
    }

    [Fact]
    public void Conjugate_negates_the_vector_part()
    {
        Quaternion quaternion = new(1f, 2f, 3f, 4f);
        Quaternion conjugate = quaternion.Conjugate();

        Assert.Equal(-1f, conjugate.X);
        Assert.Equal(-2f, conjugate.Y);
        Assert.Equal(-3f, conjugate.Z);
        Assert.Equal(4f, conjugate.W);
    }

    [Fact]
    public void Inverse_returns_the_reciprocal_quaternion()
    {
        Quaternion quaternion = new(1f, 2f, 2f, 2f);
        Quaternion inverse = quaternion.Inverse();

        Assert.Equal(-1f / 13f, inverse.X, 5);
        Assert.Equal(-2f / 13f, inverse.Y, 5);
        Assert.Equal(-2f / 13f, inverse.Z, 5);
        Assert.Equal(2f / 13f, inverse.W, 5);
    }

    [Fact]
    public void Zero_quaternion_cannot_be_inverted()
    {
        Assert.Throws<InvalidOperationException>(() => new Quaternion().Inverse());
    }

    [Fact]
    public void Dot_calculates_the_scalar_product()
    {
        Quaternion a = new(1f, 2f, 3f, 4f);
        Quaternion b = new(5f, 6f, 7f, 8f);

        Assert.Equal(70f, a.Dot(b), 5);
        Assert.Equal(70f, Quaternion.Dot(a, b), 5);
    }

    [Fact]
    public void IsIdentity_accepts_small_tolerances()
    {
        Quaternion almostIdentity = new(1e-7f, -1e-7f, 0f, 1f - 1e-7f);

        Assert.True(almostIdentity.IsIdentity());
        Assert.False(new Quaternion(0f, 0f, 0f, 0.9f).IsIdentity());
    }

    [Fact]
    public void Arithmetic_operators_add_subtract_and_multiply_quaternions()
    {
        Quaternion a = new(1f, 2f, 3f, 4f);
        Quaternion b = new(5f, 6f, 7f, 8f);

        Assert.Equal(new Quaternion(6f, 8f, 10f, 12f), a + b);
        Assert.Equal(new Quaternion(-4f, -4f, -4f, -4f), a - b);
        Assert.Equal(new Quaternion(24f, 48f, 48f, -6f), a * b);

        Assert.Equal(a + b, Quaternion.Add(a, b));
        Assert.Equal(a - b, Quaternion.Subtract(a, b));
        Assert.Equal(a * b, Quaternion.Multiply(a, b));
    }

    [Fact]
    public void Scalar_operators_multiply_and_divide_all_components()
    {
        Quaternion quaternion = new(2f, 4f, 6f, 8f);

        Assert.Equal(new Quaternion(4f, 8f, 12f, 16f), quaternion * 2f);
        Assert.Equal(new Quaternion(4f, 8f, 12f, 16f), 2f * quaternion);
        Assert.Equal(new Quaternion(1f, 2f, 3f, 4f), quaternion / 2f);
        Assert.Equal(quaternion * 2f, Quaternion.Multiply(quaternion, 2f));
        Assert.Equal(quaternion / 2f, Quaternion.Divide(quaternion, 2f));
    }

    [Fact]
    public void Equality_operators_compare_all_components()
    {
        Quaternion a = new(1f, 2f, 3f, 4f);
        Quaternion b = new(1f, 2f, 3f, 4f);
        Quaternion c = new(1f, 2f, 3f, 5f);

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
        Quaternion rotation = Quaternion.FromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 2f);
        Vector3 result = rotation.RotateVector(new Vector3(1f, 0f, 0f));

        Assert.Equal(0f, result.X, 5);
        Assert.Equal(1f, result.Y, 5);
        Assert.Equal(0f, result.Z, 5);
        Assert.Equal(MathF.Sqrt(0.5f), rotation.W, 5);
        Assert.Equal(MathF.Sqrt(0.5f), rotation.Z, 5);
    }

    [Fact]
    public void Euler_conversion_round_trip_preserves_rotation()
    {
        EulerAngles angles = new(0.2f, -0.4f, 0.6f);
        Quaternion quaternion = Quaternion.FromEulerAngles(angles);
        EulerAngles result = quaternion.ToEulerAngles();

        Assert.Equal(angles.Pitch, result.Pitch, 5);
        Assert.Equal(angles.Yaw, result.Yaw, 5);
        Assert.Equal(angles.Roll, result.Roll, 5);
    }

    [Fact]
    public void Matrix_conversion_round_trip_preserves_rotation()
    {
        Quaternion original = Quaternion.FromAxisAngle(new Vector3(0f, 1f, 0f), MathF.PI / 3f);

        Matrix3x3 matrix = original.ToRotationMatrix();
        Quaternion result = Quaternion.FromRotationMatrix(matrix);
        Vector3 originalResult = original.RotateVector(new Vector3(1f, 2f, 3f));
        Vector3 matrixResult = result.RotateVector(new Vector3(1f, 2f, 3f));

        Assert.Equal(originalResult.X, matrixResult.X, 5);
        Assert.Equal(originalResult.Y, matrixResult.Y, 5);
        Assert.Equal(originalResult.Z, matrixResult.Z, 5);
        Assert.Equal(1f, matrix.Determinant(), 5);
    }

    [Fact]
    public void Matrix4x4_conversion_matches_matrix3x3_rotation()
    {
        Quaternion quaternion = Quaternion.FromAxisAngle(new Vector3(1f, 0f, 0f), 0.7f);
        Matrix4x4 matrix4 = quaternion.ToRotationMatrix4x4();
        Quaternion result = Quaternion.FromRotationMatrix(matrix4);

        Vector3 source = new(1f, 2f, 3f);
        Vector3 expected = quaternion.RotateVector(source);
        Vector3 actual = result.RotateVector(source);

        Assert.Equal(expected.X, actual.X, 5);
        Assert.Equal(expected.Y, actual.Y, 5);
        Assert.Equal(expected.Z, actual.Z, 5);
        Assert.Equal(1f, matrix4.M44);
    }

    [Fact]
    public void LookRotation_orients_forward_axis()
    {
        Quaternion rotation = Quaternion.LookRotation(new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f));
        Vector3 forward = rotation.RotateVector(new Vector3(0f, 0f, 1f));

        Assert.Equal(0f, forward.X, 5);
        Assert.Equal(0f, forward.Y, 5);
        Assert.Equal(1f, forward.Z, 5);
    }

    [Fact]
    public void LookRotation_rejects_zero_and_parallel_vectors()
    {
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(), new Vector3(0f, 1f, 0f)));
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(0f, 0f, 1f), new Vector3()));
        Assert.Throws<ArgumentException>(() =>
            Quaternion.LookRotation(new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, 2f)));
    }
}
