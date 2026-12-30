using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Units;

public class QuantityTests
{
    [Fact]
    public void Quantity_stores_si_value_and_exposes_selected_unit_value()
    {
        Quantity<Length> distance = new(1.5d, UnitsSI.Kilometer);

        Assert.Equal(1500d, distance.SIValue, 10);
        Assert.Equal(1.5d, distance.Value, 10);
        Assert.Equal(UnitsSI.Kilometer, distance.Unit);
        Assert.EndsWith(" km", distance.ToString());

        Quantity<Length> inMeters = distance.ToUnit(UnitsSI.Meter);
        Assert.Equal(1500d, inMeters.Value, 10);
        Assert.EndsWith(" m", inMeters.ToString());
    }

    [Fact]
    public void Quantity_supports_same_kind_arithmetic()
    {
        Quantity<Length> centimeters = new(100d, UnitsSI.Centimeter);
        Quantity<Length> meters = new(1d, UnitsSI.Meter);

        Quantity<Length> sum = centimeters + meters;
        Assert.Equal(2d, sum.SIValue, 10);
        Assert.Equal(200d, sum.Value, 10);

        Quantity<Length> difference = meters - centimeters;
        Assert.Equal(0d, difference.SIValue, 10);

        Quantity<Length> scaled = 2.5d * meters;
        Assert.Equal(2.5d, scaled.SIValue, 10);
        Assert.Equal(2.5d, scaled.Value, 10);

        Quantity<Length> divided = meters / 4d;
        Assert.Equal(0.25d, divided.SIValue, 10);
    }

    [Fact]
    public void Subtracting_celsius_temperatures_gives_a_difference_without_offset()
    {
        Quantity<Temperature> warm = new(20d, UnitsSI.Celsius);
        Quantity<Temperature> cold = new(10d, UnitsSI.Celsius);

        Quantity<Temperature> difference = warm - cold;

        Assert.Equal(10d, difference.SIValue, 10);
        Assert.Equal(10d, difference.Value, 10);
        Assert.Equal(UnitsSI.Celsius.DifferenceUnit, difference.Unit);
        Assert.EndsWith(" Δ°C", difference.ToString());
        Assert.Equal(-10d, (cold - warm).Value, 10);
        Assert.Equal(5d, (difference / 2d).Value, 10);
    }

    [Fact]
    public void Celsius_temperature_can_be_shifted_by_a_difference()
    {
        Quantity<Temperature> temperature = new(20d, UnitsSI.Celsius);
        Quantity<Temperature>[] steps =
        [
            new(5d, UnitsSI.Celsius.DifferenceUnit),
            new(5d, UnitsSI.Kelvin)
        ];

        foreach (Quantity<Temperature> step in steps)
        {
            Quantity<Temperature>[] raised = [temperature + step, step + temperature];
            foreach (Quantity<Temperature> result in raised)
            {
                Assert.Equal(25d, result.Value, 10);
                Assert.Equal(UnitsSI.Celsius, result.Unit);
            }

            Assert.Equal(15d, (temperature - step).Value, 10);
            Assert.Equal(UnitsSI.Celsius, (temperature - step).Unit);
        }
    }

    [Fact]
    public void Celsius_temperatures_can_be_averaged()
    {
        Quantity<Temperature> average =
            (new Quantity<Temperature>(20d, UnitsSI.Celsius)
             + new Quantity<Temperature>(10d, UnitsSI.Celsius)) / 2d;

        Assert.Equal(15d, average.Value, 10);
        Assert.Equal(UnitsSI.Celsius, average.Unit);
    }

    [Fact]
    public void QuantityFromSI_uses_display_unit_without_reapplying_conversion()
    {
        Quantity<Length> distance = Quantity<Length>.FromSI(1500d, UnitsSI.Meter);

        Assert.Equal(1500d, distance.SIValue, 10);
        Assert.Equal(1500d, distance.Value, 10);
        Assert.Equal(1.5d, distance.ToUnit(UnitsSI.Kilometer).Value, 10);
    }

    [Fact]
    public void QuantityOperations_multiply_checks_dimensions()
    {
        Unit<Area> squareMeter = new("m²", 1d);
        Quantity<Length> length = new(3d, UnitsSI.Meter);
        Quantity<Length> width = new(4d, UnitsSI.Meter);

        Quantity<Area> area = QuantityOperations.Multiply(length, width, squareMeter);

        Assert.Equal(12d, area.SIValue, 10);
        Assert.Equal(12d, area.Value, 10);

        Unit<Force> invalidForceUnit = new("N", 1d);
        Assert.Throws<InvalidOperationException>(() =>
            QuantityOperations.Multiply(length, width, invalidForceUnit));
    }

    [Fact]
    public void QuantityOperations_divide_checks_zero_and_dimensions()
    {
        Quantity<Length> distance = new(100d, UnitsSI.Meter);
        Quantity<Time> time = new(10d, UnitsSI.Second);
        Quantity<Velocity> velocity =
            QuantityOperations.Divide(distance, time, UnitsSI.MetersPerSecond);

        Assert.Equal(10d, velocity.SIValue, 10);
        Assert.Equal(10d, velocity.Value, 10);

        Quantity<Time> zeroTime = new(0d, UnitsSI.Second);
        Assert.Throws<DivideByZeroException>(() =>
            QuantityOperations.Divide(distance, zeroTime, UnitsSI.MetersPerSecond));

        Unit<Energy> invalidEnergyUnit = new("J", 1d);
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
