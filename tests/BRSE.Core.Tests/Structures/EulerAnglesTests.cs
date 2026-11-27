using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class EulerAnglesTests
{
    [Fact]
    public void Zero_is_null_orientation()
    {
        Assert.Equal(0d, EulerAngles.Zero.Pitch);
        Assert.Equal(0d, EulerAngles.Zero.Yaw);
        Assert.Equal(0d, EulerAngles.Zero.Roll);
    }

    [Fact]
    public void Degree_and_radian_conversions_match()
    {
        EulerAngles degrees = new(90d, 180d, -270d);
        EulerAngles radians = degrees.ToRadians();

        Assert.Equal(Math.PI / 2d, radians.Pitch, 5);
        Assert.Equal(Math.PI, radians.Yaw, 5);
        Assert.Equal(-3d * Math.PI / 2d, radians.Roll, 5);

        EulerAngles result = radians.ToDegrees();
        Assert.Equal(90d, result.Pitch, 5);
        Assert.Equal(180d, result.Yaw, 5);
        Assert.Equal(-270d, result.Roll, 5);
    }

    [Fact]
    public void Addition_subtraction_and_scalar_multiplication_work()
    {
        EulerAngles a = new(0.1d, 0.2d, 0.3d);
        EulerAngles b = new(0.4d, 0.5d, 0.6d);

        EulerAngles sum = a + b;
        Assert.Equal(0.5d, sum.Pitch, 5);
        Assert.Equal(0.7d, sum.Yaw, 5);
        Assert.Equal(0.9d, sum.Roll, 5);

        EulerAngles difference = a - b;
        Assert.Equal(-0.3d, difference.Pitch, 5);
        Assert.Equal(-0.3d, difference.Yaw, 5);
        Assert.Equal(-0.3d, difference.Roll, 5);

        EulerAngles scaledLeft = 2d * a;
        EulerAngles scaledRight = a * 2d;
        Assert.Equal(0.2d, scaledLeft.Pitch, 5);
        Assert.Equal(0.4d, scaledLeft.Yaw, 5);
        Assert.Equal(0.6d, scaledLeft.Roll, 5);
        Assert.Equal(scaledLeft, scaledRight);

        EulerAngles divided = a / 2d;
        Assert.Equal(0.05d, divided.Pitch, 5);
        Assert.Equal(0.1d, divided.Yaw, 5);
        Assert.Equal(0.15d, divided.Roll, 5);
    }

    [Fact]
    public void Equality_and_inequality_compare_all_components()
    {
        EulerAngles a = new(0.1d, 0.2d, 0.3d);
        EulerAngles b = new(0.1d, 0.2d, 0.3d);
        EulerAngles c = new(0.1d, 0.2d, 0.4d);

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
        EulerAngles angles = new(3d * Math.PI, -3d * Math.PI, Math.PI);
        EulerAngles normalized = angles.Normalize();

        Assert.InRange(normalized.Pitch, -Math.PI, Math.PI);
        Assert.InRange(normalized.Yaw, -Math.PI, Math.PI);
        Assert.InRange(normalized.Roll, -Math.PI, Math.PI);

        EulerAngles wrapped = EulerAngles.WrapAngles(
            new EulerAngles(4d, -4d, 0d),
            0d,
            2d * Math.PI);

        Assert.InRange(wrapped.Pitch, 0d, 2d * Math.PI);
        Assert.InRange(wrapped.Yaw, 0d, 2d * Math.PI);
        Assert.InRange(wrapped.Roll, 0d, 2d * Math.PI);
    }

    [Fact]
    public void Quaternion_and_matrix_conversion_round_trip()
    {
        EulerAngles source = new(0.2d, -0.4d, 0.6d);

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

        Assert.Equal(1d, matrix.Determinant(), 5);
    }
}
