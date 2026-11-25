using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public interface ICoordinateSystem3D : ICoordinateSystem
{
    public Vector3 ToVector();
}