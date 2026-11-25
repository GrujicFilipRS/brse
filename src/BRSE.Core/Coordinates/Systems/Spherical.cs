using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public readonly struct SphericalCoordinates : ICoordinateSystem3D
{
    public double Radius { get; }
    public double Inclination { get; }
    public double Azimuth { get; }

    public SphericalCoordinates(double radius, double inclination, double azimuth)
    {
        Radius = radius;
        Inclination = inclination;
        Azimuth = azimuth;
    }

    public Vector3 ToVector() => new(
        Radius * Math.Sin(Inclination) * Math.Cos(Azimuth),
        Radius * Math.Sin(Inclination) * Math.Sin(Azimuth),
        Radius * Math.Cos(Inclination)
    );
}