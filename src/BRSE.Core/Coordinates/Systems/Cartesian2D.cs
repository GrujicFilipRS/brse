using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public readonly struct CartesianCoordinates2D : ICoordinateSystem2D
{
    public double X { get; }
    public double Y { get; }

    public CartesianCoordinates2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public Vector2 ToVector() => new(X, Y);
}