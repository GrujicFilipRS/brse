using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public sealed class ReferenceFrame
{
    public string Name { get; }

    public ReferenceFrame? Parent { get; }

    public CartesianCoordinates3D Position { get; }

    public Quaternion Orientation { get; }

    public ReferenceFrame(
        string name,
        ReferenceFrame? parent,
        CartesianCoordinates3D position,
        Quaternion orientation)
    {
        Name = name;
        Parent = parent;
        Position = position;
        Orientation = orientation;
    }
}