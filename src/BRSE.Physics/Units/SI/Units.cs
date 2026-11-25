/**
 * Contains definitions for various SI units of measurement and their associated quantity kinds.
 */

using BSRE.Physics.Units.Core;
using BSRE.Physics.Units.Quantities;

namespace BSRE.Physics.Units.SI;

public static class Units
{
    // Length
    public static readonly Unit<Length> Meter =
        new("m", 1);

    public static readonly Unit<Length> Kilometer =
        new("km", 1000);

    public static readonly Unit<Length> Centimeter =
        new("cm", 0.01f);

    public static readonly Unit<Length> Millimeter =
        new("mm", 0.001f);

    // Mass
    public static readonly Unit<Mass> Kilogram =
        new("kg", 1);

    public static readonly Unit<Mass> Gram =
        new("g", 0.001f);

    // Time
    public static readonly Unit<Time> Second =
        new("s", 1);

    public static readonly Unit<Time> Millisecond =
        new("ms", 0.001f);

    // Temperature
    public static readonly Unit<Temperature> Kelvin =
        new("K", 1);

    public static readonly Unit<Temperature> Celsius =
        new("°C", 1, 273.15f);

    // Velocity
    public static readonly Unit<Velocity> MetersPerSecond =
        new("m/s", 1);

    public static readonly Unit<Velocity> KilometersPerHour =
        new("km/h", 1f / 3.6f);

    // Acceleration
    public static readonly Unit<Acceleration> MetersPerSecondSquared =
        new("m/s²", 1);

    // Force
    public static readonly Unit<Force> Newton =
        new("N", 1);

    // Energy
    public static readonly Unit<Energy> Joule =
        new("J", 1);

    // Pressure
    public static readonly Unit<Pressure> Pascal =
        new("Pa", 1);

    public static readonly Unit<Pressure> Kilopascal =
        new("kPa", 1000);

    public static readonly Unit<Pressure> Bar =
        new("bar", 100000);

    // Angular velocity
    public static readonly Unit<AngularVelocity> RadiansPerSecond =
        new("rad/s", 1);
}