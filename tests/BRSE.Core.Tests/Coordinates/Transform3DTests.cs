using BRSE.Core.Coordinates;
using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Coordinates;

public class Transform3DTests
{
    [Fact]
    public void Constructor_preserves_position_and_normalizes_rotation()
    {
        Vector3 position = new(10d, -3d, 7d);
        Quaternion rotation = new(0d, 0d, 2d, 2d);

        Transform3D transform = new(position, rotation);

        AssertVector3(transform.Position, 10d, -3d, 7d);
        Assert.Equal(Math.Sqrt(0.5d), transform.Rotation.Z, 5);
        Assert.Equal(Math.Sqrt(0.5d), transform.Rotation.W, 5);
        Assert.True(transform.Rotation.IsNormalized());
    }

    [Fact]
    public void Identity_transform_leaves_points_and_directions_unchanged()
    {
        Transform3D transform = new(
            new Vector3(),
            Quaternion.Identity);
        Vector3 point = new(3d, -4d, 5d);
        Vector3 direction = new(-2d, 6d, 1d);

        AssertVector3(transform.TransformPoint(point), 3d, -4d, 5d);
        AssertVector3(transform.TransformDirection(direction), -2d, 6d, 1d);
        AssertVector3(transform.InverseTransformPoint(point), 3d, -4d, 5d);
        AssertVector3(transform.InverseTransformDirection(direction), -2d, 6d, 1d);
    }

    [Fact]
    public void TransformPoint_rotates_then_translates()
    {
        Transform3D transform = new(
            new Vector3(10d, -2d, 3d),
            Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d));
        Vector3 point = new(1d, 0d, 0d);

        Vector3 result = transform.TransformPoint(point);

        AssertVector3(result, 10d, -1d, 3d);
    }

    [Fact]
    public void TransformDirection_applies_rotation_without_translation()
    {
        Transform3D transform = new(
            new Vector3(100d, 200d, 300d),
            Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d));

        Vector3 result = transform.TransformDirection(new Vector3(1d, 0d, 0d));

        AssertVector3(result, 0d, 1d, 0d);
    }

    [Fact]
    public void Inverse_transforms_return_original_point_and_direction()
    {
        Transform3D transform = new(
            new Vector3(10d, -2d, 3d),
            Quaternion.FromAxisAngle(new Vector3(0d, 1d, 0d), Math.PI / 3d));
        Vector3 point = new(4d, 5d, 6d);
        Vector3 direction = new(-3d, 2d, 7d);

        Vector3 transformedPoint = transform.TransformPoint(point);
        Vector3 transformedDirection = transform.TransformDirection(direction);
        Vector3 restoredPoint = transform.InverseTransformPoint(transformedPoint);
        Vector3 restoredDirection = transform.InverseTransformDirection(transformedDirection);

        AssertVector3(restoredPoint, point.X, point.Y, point.Z);
        AssertVector3(restoredDirection, direction.X, direction.Y, direction.Z);
    }

    [Fact]
    public void InverseTransformPoint_removes_translation_before_inverse_rotation()
    {
        Transform3D transform = new(
            new Vector3(10d, -2d, 3d),
            Quaternion.Identity);
        Vector3 worldPoint = new(13d, 1d, 8d);

        Vector3 result = transform.InverseTransformPoint(worldPoint);

        AssertVector3(result, 3d, 3d, 5d);
    }

    [Fact]
    public void InverseTransformDirection_ignores_translation()
    {
        Transform3D transform = new(
            new Vector3(100d, 200d, 300d),
            Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d));
        Vector3 worldDirection = new(0d, 1d, 0d);

        Vector3 result = transform.InverseTransformDirection(worldDirection);

        AssertVector3(result, 1d, 0d, 0d);
    }

    [Fact]
    public void Compose_applies_parent_then_local_rotation_and_translation()
    {
        Transform3D parent = new(
            new Vector3(10d, 0d, 0d),
            Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d));
        Transform3D local = new(
            new Vector3(1d, 0d, 0d),
            Quaternion.FromAxisAngle(new Vector3(0d, 0d, 1d), Math.PI / 2d));
        Vector3 point = new(1d, 0d, 0d);

        Transform3D composed = Transform3D.Compose(parent, local);
        Vector3 expected = parent.TransformPoint(local.TransformPoint(point));
        Vector3 actual = composed.TransformPoint(point);

        AssertVector3(composed.Position, 10d, 1d, 0d);
        AssertVector3(actual, expected.X, expected.Y, expected.Z);
    }

    [Fact]
    public void Compose_with_identity_preserves_local_transform()
    {
        Transform3D local = new(
            new Vector3(3d, 4d, 5d),
            Quaternion.FromAxisAngle(new Vector3(1d, 0d, 0d), 0.7d));

        Transform3D composed = Transform3D.Compose(
            new Transform3D(new Vector3(), Quaternion.Identity),
            local);

        AssertVector3(composed.Position, 3d, 4d, 5d);
        Assert.Equal(local.Rotation.X, composed.Rotation.X, 5);
        Assert.Equal(local.Rotation.Y, composed.Rotation.Y, 5);
        Assert.Equal(local.Rotation.Z, composed.Rotation.Z, 5);
        Assert.Equal(local.Rotation.W, composed.Rotation.W, 5);
    }

    private static void AssertVector3(Vector3 actual, double x, double y, double z)
    {
        Assert.Equal(x, actual.X, 5);
        Assert.Equal(y, actual.Y, 5);
        Assert.Equal(z, actual.Z, 5);
    }
}