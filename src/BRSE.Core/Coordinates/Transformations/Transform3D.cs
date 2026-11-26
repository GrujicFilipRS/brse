using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public readonly struct Transform3D
{
    public Vector3 Position { get; }
    public Quaternion Rotation { get; }

    public Transform3D(
        Vector3 position,
        Quaternion rotation)
    {
        Position = position;
        Rotation = rotation.Normalized();
    }

    public Vector3 TransformPoint(Vector3 point)
        => Rotation.RotateVector(point) + Position;

    public Vector3 TransformDirection(Vector3 direction)
        => Rotation.RotateVector(direction);

    public Vector3 InverseTransformPoint(Vector3 point)
        => Rotation
            .Inverse()
            .RotateVector(point - Position);

    public Vector3 InverseTransformDirection(Vector3 direction)
        => Rotation
            .Inverse()
            .RotateVector(direction);
    
    public static Transform3D Compose(
        Transform3D parent,
        Transform3D local)
    {
        Vector3 position = parent.TransformPoint(local.Position);

        Quaternion rotation =
            parent.Rotation * local.Rotation;

        return new Transform3D(position, rotation);
    }
}