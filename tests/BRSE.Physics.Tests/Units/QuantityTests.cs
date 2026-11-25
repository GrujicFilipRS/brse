using BSRE.Physics.Units.Core;
using BSRE.Physics.Units.Operations;
using BSRE.Physics.Units.Quantities;
using SIUnits = BSRE.Physics.Units.SI.Units;

namespace BRSE.Physics.Tests.Units;

public class QuantityTests
{
    [Fact]
    public void Quantity_stores_si_value_and_exposes_selected_unit_value()
    {
        Quantity<Length> distance = new(1.5f, SIUnits.Kilometer);

        Assert.Equal(1500f, distance.SIValue, 10);
        Assert.Equal(1.5f, distance.Value, 10);
        Assert.Equal(SIUnits.Kilometer, distance.Unit);
        Assert.EndsWith(" km", distance.ToString());

        Quantity<Length> inMeters = distance.ToUnit(SIUnits.Meter);
        Assert.Equal(1500f, inMeters.Value, 10);
        Assert.EndsWith(" m", inMeters.ToString());
    }

    [Fact]
    public void Quantity_supports_same_kind_arithmetic()
    {
        Quantity<Length> centimeters = new(100f, SIUnits.Centimeter);
        Quantity<Length> meters = new(1f, SIUnits.Meter);

        Quantity<Length> sum = centimeters + meters;
        Assert.Equal(2f, sum.SIValue, 10);
        Assert.Equal(200f, sum.Value, 10);

        Quantity<Length> difference = meters - centimeters;
        Assert.Equal(0f, difference.SIValue, 10);

        Quantity<Length> scaled = 2.5f * meters;
        Assert.Equal(2.5f, scaled.SIValue, 10);
        Assert.Equal(2.5f, scaled.Value, 10);

        Quantity<Length> divided = meters / 4f;
        Assert.Equal(0.25f, divided.SIValue, 10);
    }

    [Fact]
    public void QuantityFromSI_uses_display_unit_without_reapplying_conversion()
    {
        Quantity<Length> distance = Quantity<Length>.FromSI(1500f, SIUnits.Meter);

        Assert.Equal(1500f, distance.SIValue, 10);
        Assert.Equal(1500f, distance.Value, 10);
        Assert.Equal(1.5f, distance.ToUnit(SIUnits.Kilometer).Value, 10);
    }

    [Fact]
    public void QuantityOperations_multiply_checks_dimensions()
    {
        Unit<Area> squareMeter = new("m²", 1f);
        Quantity<Length> length = new(3f, SIUnits.Meter);
        Quantity<Length> width = new(4f, SIUnits.Meter);

        Quantity<Area> area = QuantityOperations.Multiply(length, width, squareMeter);

        Assert.Equal(12f, area.SIValue, 10);
        Assert.Equal(12f, area.Value, 10);

        Unit<Force> invalidForceUnit = new("N", 1f);
        Assert.Throws<InvalidOperationException>(() =>
            QuantityOperations.Multiply(length, width, invalidForceUnit));
    }

    [Fact]
    public void QuantityOperations_divide_checks_zero_and_dimensions()
    {
        Quantity<Length> distance = new(100f, SIUnits.Meter);
        Quantity<Time> time = new(10f, SIUnits.Second);
        Quantity<Velocity> velocity =
            QuantityOperations.Divide(distance, time, SIUnits.MetersPerSecond);

        Assert.Equal(10f, velocity.SIValue, 10);
        Assert.Equal(10f, velocity.Value, 10);

        Quantity<Time> zeroTime = new(0f, SIUnits.Second);
        Assert.Throws<DivideByZeroException>(() =>
            QuantityOperations.Divide(distance, zeroTime, SIUnits.MetersPerSecond));

        Unit<Energy> invalidEnergyUnit = new("J", 1f);
        Assert.Throws<InvalidOperationException>(() =>
            QuantityOperations.Divide(distance, time, invalidEnergyUnit));
    }

    [Fact]
    public void Dimension_arithmetic_supports_multiplication_and_division()
    {
        Dimension area = Length.Dimension + Length.Dimension;
        Assert.Equal(new Dimension(2, 0, 0, 0, 0, 0, 0), area);

        Dimension velocity = Length.Dimension - Time.Dimension;
        Assert.Equal(Velocity.Dimension, velocity);

        Dimension cubed = Length.Dimension * 3;
        Assert.Equal(Volume.Dimension, cubed);
    }
}
