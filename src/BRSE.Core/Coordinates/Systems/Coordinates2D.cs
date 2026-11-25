using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public interface ICoordinateSystem
{
}

public interface ICoordinateSystem2D : ICoordinateSystem
{
    public Vector2 ToVector();
}