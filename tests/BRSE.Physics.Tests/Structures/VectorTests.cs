using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Structures;

public class VectorTests
{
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
    public void Physics_vectors_support_fixed_and_general_arithmetic()
    {
        Vector2<Length> vector2 = new(
            new(1d, UnitsSI.Meter),
            new(2d, UnitsSI.Meter));
        Assert.Equal(2d, (vector2 + vector2).X.Value, 10);
        Assert.Equal(-2d, (-vector2).Y.Value, 10);
        Assert.Equal(2d, (vector2 * 2d).X.Value, 10);

        Vector4<Length> vector4 = new(
            new(1d, UnitsSI.Meter),
            new(2d, UnitsSI.Meter),
            new(3d, UnitsSI.Meter),
            new(4d, UnitsSI.Meter));
        Assert.Equal(1d, (vector4 / 2d).Y.Value, 10);

        Vector<Length> vector = new([
            new(1d, UnitsSI.Meter),
            new(2d, UnitsSI.Meter)
        ]);
        Assert.Equal(2d, (vector * 2d).Values[0].Value, 10);
        Assert.Throws<ArgumentException>(() =>
            _ = vector + new Vector<Length>(3));
        Assert.Throws<DivideByZeroException>(() => _ = vector / 0d);
    }

    [Fact]
    public void Physics_vector_operations_multiply_all_vector_shapes()
    {
        Quantity<Mass> mass = new(2d, UnitsSI.Kilogram);

        Vector2<Acceleration> vector2 = new(
            new(1d, UnitsSI.MetersPerSecondSquared),
            new(2d, UnitsSI.MetersPerSecondSquared));
        Assert.Equal(2d, Vector2Operations.Multiply(mass, vector2, UnitsSI.Newton).X.Value, 10);

        Vector4<Acceleration> vector4 = new(
            new(1d, UnitsSI.MetersPerSecondSquared),
            new(2d, UnitsSI.MetersPerSecondSquared),
            new(3d, UnitsSI.MetersPerSecondSquared),
            new(4d, UnitsSI.MetersPerSecondSquared));
        Assert.Equal(8d, Vector4Operations.Multiply(mass, vector4, UnitsSI.Newton).W.Value, 10);

        Vector<Acceleration> vector = new([
            new(1d, UnitsSI.MetersPerSecondSquared),
            new(3d, UnitsSI.MetersPerSecondSquared)
        ]);
        Vector<Force> force = VectorOperations.Multiply(mass, vector, UnitsSI.Newton);
        Assert.Equal(2d, force.Values[0].Value, 10);
        Assert.Equal(6d, force.Values[1].Value, 10);
    }
}
