using BRSE.Core.Coordinates;

namespace BRSE.Core.Tests.Coordinates;

public class CoordinateConverterTests
{
    [Fact]
    public void Converts_polar_to_cartesian_through_coordinate_abstraction()
    {
        ICoordinateSystem2D source = new PolarCoordinates(5d, Math.PI / 2d);

        CartesianCoordinates2D result =
            Converter.Convert<CartesianCoordinates2D>(source);

        Assert.Equal(0d, result.X, 10);
        Assert.Equal(5d, result.Y, 10);
    }

    [Fact]
    public void Converts_cartesian_to_polar_through_coordinate_abstraction()
    {
        ICoordinateSystem2D source = new CartesianCoordinates2D(3d, 4d);

        PolarCoordinates result =
            Converter.Convert<PolarCoordinates>(source);

        Assert.Equal(5d, result.Radius, 10);
        Assert.Equal(0.9272952180016123d, result.Angle, 10);
    }

    [Fact]
    public void Converts_cartesian_to_spherical_through_coordinate_abstraction()
    {
        ICoordinateSystem3D source =
            new CartesianCoordinates3D(0d, 0d, 5d);

        SphericalCoordinates result =
            Converter.Convert<SphericalCoordinates>(source);

        Assert.Equal(5d, result.Radius, 10);
        Assert.Equal(0d, result.Inclination, 10);
        Assert.Equal(0d, result.Azimuth, 10);
    }

    [Fact]
    public void Converts_spherical_to_cartesian_through_coordinate_abstraction()
    {
        ICoordinateSystem3D source =
            new SphericalCoordinates(5d, Math.PI / 2d, 0d);

        CartesianCoordinates3D result =
            Converter.Convert<CartesianCoordinates3D>(source);

        Assert.Equal(5d, result.X, 10);
        Assert.Equal(0d, result.Y, 10);
        Assert.Equal(0d, result.Z, 10);
    }

    [Fact]
    public void Convert_2D_to_3D_sets_z_to_zero()
    {
        ICoordinateSystem2D source =
            new PolarCoordinates(5d, Math.PI / 2d);

        CartesianCoordinates3D result =
            Converter.Convert2DTo3D<CartesianCoordinates3D>(source);

        Assert.Equal(0d, result.X, 10);
        Assert.Equal(5d, result.Y, 10);
        Assert.Equal(0d, result.Z, 10);
    }

    [Fact]
    public void Convert_3D_to_2D_uses_xy_projection()
    {
        ICoordinateSystem3D source =
            new CartesianCoordinates3D(3d, 4d, 12d);

        CartesianCoordinates2D result =
            Converter.Convert3DTo2D<CartesianCoordinates2D>(source);

        Assert.Equal(3d, result.X, 10);
        Assert.Equal(4d, result.Y, 10);
    }

    [Fact]
    public void Two_type_convert_supports_2D_to_3D()
    {
        CartesianCoordinates2D source =
            new(3d, 4d);

        SphericalCoordinates result =
            Converter.Convert<CartesianCoordinates2D, SphericalCoordinates>(source);

        Assert.Equal(5d, result.Radius, 10);
        Assert.Equal(Math.PI / 2d, result.Inclination, 10);
        Assert.Equal(Math.Atan2(4d, 3d), result.Azimuth, 10);
    }
}
