using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public readonly struct PolarCoordinates : ICoordinateSystem2D
{
    public double Radius { get; }
    public double Angle { get; }

    public PolarCoordinates(double radius, double angle)
    {
        Radius = radius;
        Angle = angle;
    }

    public Vector2 ToVector() => new(Radius * Math.Cos(Angle), Radius * Math.Sin(Angle));
}