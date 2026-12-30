using BRSE.Physics.Mechanics;
using BRSE.Physics.Modelling;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Simulation.Tests;

public class PointMassSimulationTests
{
    [Fact]
    public void Run_matches_the_analytic_solution_for_uniform_gravity()
    {
        PointMassState initialState = new(
            Vector(1d, 2d, 3d, UnitsSI.Meter),
            Vector(30d, -5d, 40d, UnitsSI.MetersPerSecond));
        PointMassModel<Ball> model = new(
            new Ball(),
            initialState,
            new UniformGravity(),
            [new UniformGravitationalForce<Ball, PointMassState>()]);
        SimulationSettings settings = new(
            duration: new Quantity<Time>(2d, UnitsSI.Second),
            stepSize: new Quantity<Time>(0.1d, UnitsSI.Second),
            outputInterval: new Quantity<Time>(0.5d, UnitsSI.Second));

        SimulationResult<PointMassState> result =
            new Simulation<Ball, PointMassState, PointMassDerivative>(
                model, settings, new PointMassStateSpace()).Run();

        Assert.Equal(5, result.Samples.Count);
        foreach (SimulationSample<PointMassState> sample in result.Samples)
        {
            double t = sample.Time.SIValue;
            PointMassState state = sample.State;

            Assert.Equal(1d + 30d * t, state.Position.X.SIValue, 9);
            Assert.Equal(2d - 5d * t, state.Position.Y.SIValue, 9);
            Assert.Equal(3d + 40d * t - 9.81d * t * t / 2d, state.Position.Z.SIValue, 9);
            Assert.Equal(30d, state.Velocity.X.SIValue, 9);
            Assert.Equal(-5d, state.Velocity.Y.SIValue, 9);
            Assert.Equal(40d - 9.81d * t, state.Velocity.Z.SIValue, 9);
        }
    }

    private static Vector3<TKind> Vector<TKind>(
        double x, double y, double z, Unit<TKind> unit)
        where TKind : IQuantityKind =>
        new(new(x, unit), new(y, unit), new(z, unit));

    private sealed class Ball : IHasMass
    {
        public Quantity<Mass> Mass { get; } = new(2d, UnitsSI.Kilogram);
    }

    private sealed class UniformGravity : IGravitationalEnvironment
    {
        public Vector3<Acceleration> GravitationalField { get; } =
            Vector(0d, 0d, -9.81d, UnitsSI.MetersPerSecondSquared);
    }
}
