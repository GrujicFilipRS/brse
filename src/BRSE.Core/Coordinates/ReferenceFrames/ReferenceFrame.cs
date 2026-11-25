using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public sealed class ReferenceFrame
{
    public string Name { get; }

    public ReferenceFrame? Parent { get; }

    public Vector3 Position { get; }

    public Quaternion Orientation { get; }

    public ReferenceFrame(
        string name,
        ReferenceFrame? parent,
        Vector3 position,
        Quaternion orientation)
    {
        Name = name;
        Parent = parent;
        Position = position;
        Orientation = orientation;
    }
}