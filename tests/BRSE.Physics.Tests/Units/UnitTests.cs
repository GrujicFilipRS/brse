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
        Assert.Equal(1000f, SIUnits.Kilometer.ToSI(1f), 10);
        Assert.Equal(1f, SIUnits.Kilometer.FromSI(1000f), 10);
        Assert.Equal(0.01f, SIUnits.Centimeter.ToSI(1f), 10);
        Assert.Equal(100f, SIUnits.Centimeter.FromSI(1f), 10);
    }

    [Fact]
    public void Celsius_offset_is_applied_in_both_directions()
    {
        Assert.Equal(298.15f, SIUnits.Celsius.ToSI(25f), 10);
        Assert.Equal(25f, SIUnits.Celsius.FromSI(298.15f), 10);
    }

    [Fact]
    public void Unit_rejects_invalid_configuration()
    {
        Assert.Throws<ArgumentException>(() => new Unit<Length>(" ", 1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", 0f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", -1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", float.PositiveInfinity));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Unit<Length>("m", 1f, float.NaN));
    }

    [Fact]
    public void UnitConverter_converts_values_and_quantities()
    {
        Assert.Equal(100f, UnitConverter.ConvertValue(1f, SIUnits.Meter, SIUnits.Centimeter), 10);
        Assert.Equal(36f, UnitConverter.ConvertValue(10f, SIUnits.MetersPerSecond, SIUnits.KilometersPerHour), 10);

        Quantity<Length> distance = new(2f, SIUnits.Kilometer);
        Quantity<Length> converted = UnitConverter.Convert(distance, SIUnits.Meter);

        Assert.Equal(2000f, converted.SIValue, 10);
        Assert.Equal(2000f, converted.Value, 10);
        Assert.Equal(SIUnits.Meter, converted.Unit);
    }
}
