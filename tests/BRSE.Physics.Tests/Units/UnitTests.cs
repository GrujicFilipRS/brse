using BSRE.Physics.Units.Conversion;
using BSRE.Physics.Units.Core;
using BSRE.Physics.Units.Quantities;
using SIUnits = BSRE.Physics.Units.SI.Units;

namespace BRSE.Physics.Tests.Units;

public class UnitTests
{
    [Fact]
    public void Unit_converts_to_and_from_si_values()
    {
        Assert.Equal(1000d, SIUnits.Kilometer.ToSI(1d), 10);
        Assert.Equal(1d, SIUnits.Kilometer.FromSI(1000d), 10);
        Assert.Equal(0.01d, SIUnits.Centimeter.ToSI(1d), 10);
        Assert.Equal(100d, SIUnits.Centimeter.FromSI(1d), 10);
    }

    [Fact]
    public void Celsius_offset_is_applied_in_both_directions()
    {
        Assert.Equal(298.15d, SIUnits.Celsius.ToSI(25d), 10);
        Assert.Equal(25d, SIUnits.Celsius.FromSI(298.15d), 10);
    }

    [Fact]
    public void Unit_rejects_invalid_configuration()
    {
        Assert.Throws<ArgumentException>(() => new Unit<Length>(" ", 1d));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", 0d));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", -1d));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", double.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", 1d, double.NaN));
    }

    [Fact]
    public void UnitConverter_converts_values_and_quantities()
    {
        Assert.Equal(100d, UnitConverter.ConvertValue(1d, SIUnits.Meter, SIUnits.Centimeter), 10);
        Assert.Equal(36d, UnitConverter.ConvertValue(10d, SIUnits.MetersPerSecond, SIUnits.KilometersPerHour), 10);

        Quantity<Length> distance = new(2d, SIUnits.Kilometer);
        Quantity<Length> converted = UnitConverter.Convert(distance, SIUnits.Meter);

        Assert.Equal(2000d, converted.SIValue, 10);
        Assert.Equal(2000d, converted.Value, 10);
        Assert.Equal(SIUnits.Meter, converted.Unit);
    }
}
