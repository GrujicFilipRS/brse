using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class EulerAnglesTests
{
    [Fact]
    public void Zero_is_null_orientation()
    {
        Assert.Equal(0f, EulerAngles.Zero.Pitch);
        Assert.Equal(0f, EulerAngles.Zero.Yaw);
        Assert.Equal(0f, EulerAngles.Zero.Roll);
    }

    [Fact]
    public void Degree_and_radian_conversions_match()
    {
        EulerAngles degrees = new(90f, 180f, -270f);
        EulerAngles radians = degrees.ToRadians();

        Assert.Equal(MathF.PI / 2f, radians.Pitch, 5);
        Assert.Equal(MathF.PI, radians.Yaw, 5);
        Assert.Equal(-3f * MathF.PI / 2f, radians.Roll, 5);

        EulerAngles result = radians.ToDegrees();
        Assert.Equal(90f, result.Pitch, 5);
        Assert.Equal(180f, result.Yaw, 5);
        Assert.Equal(-270f, result.Roll, 5);
    }

    [Fact]
    public void Addition_subtraction_and_scalar_multiplication_work()
    {
        EulerAngles a = new(0.1f, 0.2f, 0.3f);
        EulerAngles b = new(0.4f, 0.5f, 0.6f);

        EulerAngles sum = a + b;
        Assert.Equal(0.5f, sum.Pitch, 5);
        Assert.Equal(0.7f, sum.Yaw, 5);
        Assert.Equal(0.9f, sum.Roll, 5);

        EulerAngles difference = a - b;
        Assert.Equal(-0.3f, difference.Pitch, 5);
        Assert.Equal(-0.3f, difference.Yaw, 5);
        Assert.Equal(-0.3f, difference.Roll, 5);

        EulerAngles scaledLeft = 2f * a;
        EulerAngles scaledRight = a * 2f;
        Assert.Equal(0.2f, scaledLeft.Pitch, 5);
        Assert.Equal(0.4f, scaledLeft.Yaw, 5);
        Assert.Equal(0.6f, scaledLeft.Roll, 5);
        Assert.Equal(scaledLeft, scaledRight);
    }

    [Fact]
    public void Equality_and_inequality_compare_all_components()
    {
        EulerAngles a = new(0.1f, 0.2f, 0.3f);
        EulerAngles b = new(0.1f, 0.2f, 0.3f);
        EulerAngles c = new(0.1f, 0.2f, 0.4f);

        Assert.True(a == b);
        Assert.False(a != b);
        Assert.True(a != c);
        Assert.True(a.Equals(b));
        Assert.True(a.Equals((object)b));
        Assert.False(a.Equals(c));
    }

    [Fact]
    public void Normalize_and_wrap_angles_keep_angles_in_the_requested_range()
    {
        EulerAngles angles = new(3f * MathF.PI, -3f * MathF.PI, MathF.PI);
        EulerAngles normalized = angles.Normalize();

        Assert.InRange(normalized.Pitch, -MathF.PI, MathF.PI);
        Assert.InRange(normalized.Yaw, -MathF.PI, MathF.PI);
        Assert.InRange(normalized.Roll, -MathF.PI, MathF.PI);

        EulerAngles wrapped = EulerAngles.WrapAngles(
            new EulerAngles(4f, -4f, 0f),
            0f,
            2f * MathF.PI);

        Assert.InRange(wrapped.Pitch, 0f, 2f * MathF.PI);
        Assert.InRange(wrapped.Yaw, 0f, 2f * MathF.PI);
        Assert.InRange(wrapped.Roll, 0f, 2f * MathF.PI);
    }

    [Fact]
    public void Quaternion_and_matrix_conversion_round_trip()
    {
        EulerAngles source = new(0.2f, -0.4f, 0.6f);

        Quaternion quaternion = source.ToQuaternion();
        EulerAngles fromQuaternion = EulerAngles.FromQuaternion(quaternion);

        Assert.Equal(source.Pitch, fromQuaternion.Pitch, 5);
        Assert.Equal(source.Yaw, fromQuaternion.Yaw, 5);
        Assert.Equal(source.Roll, fromQuaternion.Roll, 5);

        Matrix3x3 matrix = source.ToRotationMatrix();
        EulerAngles fromMatrix = EulerAngles.FromRotationMatrix(matrix);

        Assert.Equal(source.Pitch, fromMatrix.Pitch, 5);
        Assert.Equal(source.Yaw, fromMatrix.Yaw, 5);
        Assert.Equal(source.Roll, fromMatrix.Roll, 5);

        Assert.Equal(1f, matrix.Determinant(), 5);
    }
}
