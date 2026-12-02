using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Units;

public class UnitTests
{
    [Fact]
    public void Unit_converts_to_and_from_si_values()
    {
        Assert.Equal(1000d, UnitsSI.Kilometer.ToSI(1d), 10);
        Assert.Equal(1d, UnitsSI.Kilometer.FromSI(1000d), 10);
        Assert.Equal(0.01d, UnitsSI.Centimeter.ToSI(1d), 10);
        Assert.Equal(100d, UnitsSI.Centimeter.FromSI(1d), 10);
    }

    [Fact]
    public void Celsius_offset_is_applied_in_both_directions()
    {
        Assert.Equal(298.15d, UnitsSI.Celsius.ToSI(25d), 10);
        Assert.Equal(25d, UnitsSI.Celsius.FromSI(298.15d), 10);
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
        Assert.Equal(100d, UnitConverter.ConvertValue(1d, UnitsSI.Meter, UnitsSI.Centimeter), 10);
        Assert.Equal(36d, UnitConverter.ConvertValue(10d, UnitsSI.MetersPerSecond, UnitsSI.KilometersPerHour), 10);

        Quantity<Length> distance = new(2d, UnitsSI.Kilometer);
        Quantity<Length> converted = UnitConverter.Convert(distance, UnitsSI.Meter);

        Assert.Equal(2000d, converted.SIValue, 10);
        Assert.Equal(2000d, converted.Value, 10);
        Assert.Equal(UnitsSI.Meter, converted.Unit);
    }
}
