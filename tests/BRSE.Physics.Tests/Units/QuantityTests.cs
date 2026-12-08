using BRSE.Physics.Structures;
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
    public void Vector3Operations_multiply_quantity_and_vector_returns_product_kind()
    {
        Quantity<Mass> mass = new(1d, UnitsSI.Kilogram);
        Vector3<Acceleration> acceleration = new(
            new(2d, UnitsSI.MetersPerSecondSquared),
            new(3d, UnitsSI.MetersPerSecondSquared),
            new(4d, UnitsSI.MetersPerSecondSquared));

        Vector3<Force> force =
            Vector3Operations.Multiply(mass, acceleration, UnitsSI.Newton);

        Assert.Equal(2d, force.X.Value, 10);
        Assert.Equal(3d, force.Y.Value, 10);
        Assert.Equal(4d, force.Z.Value, 10);
        Assert.Equal(UnitsSI.Newton, force.X.Unit);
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
