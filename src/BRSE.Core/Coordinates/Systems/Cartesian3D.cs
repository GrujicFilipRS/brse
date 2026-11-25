using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public readonly struct CartesianCoordinates3D : ICoordinateSystem3D
{
    public double X { get; }
    public double Y { get; }
    public double Z { get; }

    public CartesianCoordinates3D(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public Vector3 ToVector() => new(X, Y, Z);
}