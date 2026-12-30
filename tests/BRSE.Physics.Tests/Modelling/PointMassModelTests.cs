using BRSE.Physics.Mechanics;
using BRSE.Physics.Modelling;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Modelling;

public class PointMassModelTests
{
    private static readonly PointMassState InitialState = new(
        Vector(1d, 2d, 3d, UnitsSI.Meter),
        Vector(4d, 5d, 6d, UnitsSI.MetersPerSecond));

    [Fact]
    public void Derivative_divides_the_sum_of_forces_by_mass()
    {
        PointMassModel<TestBody> model = new(
            new TestBody(2d),
            InitialState,
            new TestEnvironment(),
            [
                new UniformGravitationalForce<TestBody, PointMassState>(),
                new ConstantForce(Vector(6d, -4d, 2d, UnitsSI.Newton))
            ]);

        PointMassDerivative derivative = model.Derivative(
            new Quantity<Time>(0d, UnitsSI.Second), InitialState);

        Assert.Equal(InitialState.Velocity, derivative.Velocity);
        Assert.Equal(3d, derivative.Acceleration.X.SIValue, 12);
        Assert.Equal(-2d, derivative.Acceleration.Y.SIValue, 12);
        Assert.Equal(-8.81d, derivative.Acceleration.Z.SIValue, 12);
    }

    [Fact]
    public void Derivative_has_no_acceleration_without_forces()
    {
        PointMassModel<TestBody> model = new(
            new TestBody(2d), InitialState, new TestEnvironment(), []);

        PointMassDerivative derivative = model.Derivative(
            new Quantity<Time>(0d, UnitsSI.Second), InitialState);

        Assert.Equal(
            Vector(0d, 0d, 0d, UnitsSI.MetersPerSecondSquared),
            derivative.Acceleration);
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    public void Constructor_rejects_invalid_mass(double mass)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new PointMassModel<TestBody>(
            new TestBody(mass), InitialState, new TestEnvironment(), []));
    }

    private static Vector3<TKind> Vector<TKind>(
        double x, double y, double z, Unit<TKind> unit)
        where TKind : IQuantityKind =>
        new(new(x, unit), new(y, unit), new(z, unit));

    private sealed class TestBody(double kilograms) : IHasMass
    {
        public Quantity<Mass> Mass { get; } = new(kilograms, UnitsSI.Kilogram);
    }

    private sealed class TestEnvironment : IGravitationalEnvironment
    {
        public Vector3<Acceleration> GravitationalField { get; } =
            Vector(0d, 0d, -9.81d, UnitsSI.MetersPerSecondSquared);
    }

    private sealed class ConstantForce(Vector3<Force> value)
        : IForce<TestBody, PointMassState>
    {
        public Vector3<Force> Evaluate(
            TestBody system,
            PointMassState state,
            IPhysicalEnvironment environment,
            Quantity<Time> time) => value;
    }
}
