using BRSE.Core.Structures;

namespace BRSE.Core.Coordinates;

public class Converter
{
    public static TTarget Convert<TTarget>(object source)
        where TTarget : struct
    {
        ArgumentNullException.ThrowIfNull(source);

        object result = source switch
        {
            ICoordinateSystem2D source2D
                when typeof(TTarget).IsAssignableTo(typeof(ICoordinateSystem2D))
                => Convert2D(source2D.ToVector(), typeof(TTarget)),

            ICoordinateSystem2D source2D
                when typeof(TTarget).IsAssignableTo(typeof(ICoordinateSystem3D))
                => Convert2DTo3D(source2D, typeof(TTarget)),

            ICoordinateSystem3D source3D
                when typeof(TTarget).IsAssignableTo(typeof(ICoordinateSystem2D))
                => Convert3DTo2D(source3D.ToVector(), typeof(TTarget)),

            ICoordinateSystem3D source3D
                when typeof(TTarget).IsAssignableTo(typeof(ICoordinateSystem3D))
                => Convert3D(source3D.ToVector(), typeof(TTarget)),

            _ => throw new NotSupportedException(
                $"Conversion from {source.GetType().Name} " +
                $"to {typeof(TTarget).Name} is not supported.")
        };

        return (TTarget)result;
    }

    public static TTarget Convert<TSource, TTarget>(TSource source)
        where TSource : ICoordinateSystem
        where TTarget : struct, ICoordinateSystem
    {
        return Convert<TTarget>(source);
    }

    public static TTarget Convert2DTo3D<TTarget>(
        ICoordinateSystem2D source)
        where TTarget : struct, ICoordinateSystem3D
    {
        object result = Convert2DTo3D(source, typeof(TTarget));
        return (TTarget)result;
    }

    public static TTarget Convert3DTo2D<TTarget>(
        ICoordinateSystem3D source)
        where TTarget : struct, ICoordinateSystem2D
    {
        object result = Convert3DTo2D(source.ToVector(), typeof(TTarget));
        return (TTarget)result;
    }

    public static TTarget ConvertTo3D<TTarget>(
        ICoordinateSystem2D source)
        where TTarget : struct, ICoordinateSystem3D
    {
        return Convert2DTo3D<TTarget>(source);
    }

    public static TTarget ConvertTo2D<TTarget>(
        ICoordinateSystem3D source)
        where TTarget : struct, ICoordinateSystem2D
    {
        return Convert3DTo2D<TTarget>(source);
    }

    private static object Convert2D(
        Vector2 vector,
        Type targetType)
    {
        if (targetType == typeof(CartesianCoordinates2D))
        {
            return new CartesianCoordinates2D(vector.X, vector.Y);
        }

        if (targetType == typeof(PolarCoordinates))
        {
            return new PolarCoordinates(
                vector.Magnitude(),
                Math.Atan2(vector.Y, vector.X));
        }

        throw UnsupportedTarget(targetType);
    }

    private static object Convert2DTo3D(
        ICoordinateSystem2D source,
        Type targetType)
    {
        Vector2 vector = source.ToVector();
        Vector3 vector3D = new(vector.X, vector.Y, 0d);

        return targetType switch
        {
            _ when targetType == typeof(CartesianCoordinates3D)
                => new CartesianCoordinates3D(vector3D.X, vector3D.Y, vector3D.Z),
            _ when targetType == typeof(SphericalCoordinates)
                => ConvertVectorToSpherical(vector3D),
            _ => throw UnsupportedTarget(targetType)
        };
    }

    private static object Convert3DTo2D(
        Vector3 vector,
        Type targetType)
    {
        Vector2 vector2D = new(vector.X, vector.Y);

        if (targetType == typeof(CartesianCoordinates2D))
        {
            return new CartesianCoordinates2D(vector2D.X, vector2D.Y);
        }

        if (targetType == typeof(PolarCoordinates))
        {
            return new PolarCoordinates(
                vector2D.Magnitude(),
                Math.Atan2(vector2D.Y, vector2D.X));
        }

        throw UnsupportedTarget(targetType);
    }

    private static object Convert3D(
        Vector3 vector,
        Type targetType)
    {
        if (targetType == typeof(CartesianCoordinates3D))
        {
            return new CartesianCoordinates3D(vector.X, vector.Y, vector.Z);
        }

        if (targetType == typeof(SphericalCoordinates))
        {
            return ConvertVectorToSpherical(vector);
        }

        throw UnsupportedTarget(targetType);
    }

    private static SphericalCoordinates ConvertVectorToSpherical(
        Vector3 vector)
    {
        double radius = vector.Magnitude();
        if (radius == 0d)
        {
            return new SphericalCoordinates(0d, 0d, 0d);
        }

        double inclination = Math.Acos(
            Math.Clamp(vector.Z / radius, -1d, 1d));
        double azimuth = Math.Atan2(vector.Y, vector.X);

        return new SphericalCoordinates(radius, inclination, azimuth);
    }

    private static NotSupportedException UnsupportedTarget(Type targetType)
    {
        return new NotSupportedException(
            $"Conversion to {targetType.Name} is not supported.");
    }
}