using BRSE.Physics.Mechanics;
using BRSE.Physics.Modelling;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Fields;

public class UniformGravitationalForceTests
{
    [Fact]
    public void Uniform_gravitational_force_uses_gravitational_environment_capability()
    {
        TestBody body = new();
        EarthEnvironment environment = new();
        UniformGravitationalForce<TestBody, TestState> force = new();

        Vector3<Force> result = force.Evaluate(
            body,
            new TestState(0d),
            environment,
            new Quantity<Time>(0d, UnitsSI.Second));

        Assert.Equal(-19.62d, result.Z.SIValue, 12);
    }

    private sealed class TestBody : IHasMass
    {
        public Quantity<Mass> Mass { get; } = new(2d, UnitsSI.Kilogram);
    }

    private sealed class EarthEnvironment : IGravitationalEnvironment
    {
        public Vector3<Acceleration> GravitationalField { get; } = new(
            new Quantity<Acceleration>(0d, UnitsSI.MetersPerSecondSquared),
            new Quantity<Acceleration>(0d, UnitsSI.MetersPerSecondSquared),
            new Quantity<Acceleration>(-9.81d, UnitsSI.MetersPerSecondSquared));
    }

    private readonly record struct TestState(double Value) : IPhysicalState;
}
