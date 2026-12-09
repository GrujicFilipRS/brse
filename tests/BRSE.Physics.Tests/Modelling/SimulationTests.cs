using BRSE.Numerics.DifferentialEquations;
using BRSE.Physics.Modelling;
using BRSE.Physics.Units;

namespace BRSE.Physics.Tests.Modelling;

public class SimulationTests
{
    [Fact]
    public void Run_samples_at_output_intervals_and_includes_the_final_state()
    {
        SimulationSettings settings = new(
            duration: new Quantity<Time>(1d, UnitsSI.Second),
            stepSize: new Quantity<Time>(0.3d, UnitsSI.Second),
            outputInterval: new Quantity<Time>(0.5d, UnitsSI.Second));
        Simulation<TestSystem, TestState, double> simulation = new(
            new ConstantDerivativeModel(),
            settings,
            new TestStateSpace());

        SimulationResult<TestState> result = simulation.Run();

        Assert.Equal(new[] { 0d, 0.5d, 1d },
            result.Samples.Select(sample => sample.Time.SIValue).ToArray());
        Assert.Equal(0d, result.Samples[0].State.Value, 12);
        Assert.Equal(1d, result.Samples[1].State.Value, 12);
        Assert.Equal(2d, result.Samples[2].State.Value, 12);
    }

    [Fact]
    public void Run_omits_initial_state_when_configured_and_still_samples_final_state()
    {
        SimulationSettings settings = new(
            duration: new Quantity<Time>(300d, UnitsSI.Millisecond),
            stepSize: new Quantity<Time>(200d, UnitsSI.Millisecond),
            outputInterval: new Quantity<Time>(500d, UnitsSI.Millisecond))
        {
            IncludeInitialState = false
        };
        Simulation<TestSystem, TestState, double> simulation = new(
            new ConstantDerivativeModel(),
            settings,
            new TestStateSpace());

        SimulationResult<TestState> result = simulation.Run();

        SimulationSample<TestState> sample = Assert.Single(result.Samples);
        Assert.Equal(0.3d, sample.Time.SIValue, 12);
        Assert.Equal(0.6d, sample.State.Value, 12);
    }

    [Fact]
    public void Run_uses_the_default_Runge_Kutta_stepper()
    {
        SimulationSettings settings = new(
            duration: new Quantity<Time>(1d, UnitsSI.Second),
            stepSize: new Quantity<Time>(0.1d, UnitsSI.Second));
        Simulation<TestSystem, TestState, double> simulation = new(
            new ExponentialModel(),
            settings,
            new TestStateSpace());

        SimulationResult<TestState> result = simulation.Run();

        Assert.Equal(Math.E, result.FinalSample.State.Value, 5);
    }

    [Fact]
    public void Settings_reject_non_positive_output_intervals()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SimulationSettings(
            new Quantity<Time>(1d, UnitsSI.Second),
            new Quantity<Time>(0.1d, UnitsSI.Second),
            new Quantity<Time>(0d, UnitsSI.Second)));
    }

    private sealed class TestSystem : IPhysicalSystem
    {
        public Quantity<Mass> Mass => new(1d, UnitsSI.Kilogram);
    }

    private readonly record struct TestState(double Value) : IPhysicalState;

    private sealed class ConstantDerivativeModel :
        IPhysicalModel<TestSystem, TestState, double>
    {
        public TestSystem System { get; } = new();

        public TestState InitialState => new(0d);

        public double Derivative(Quantity<Time> time, TestState state) => 2d;
    }

    private sealed class ExponentialModel :
        IPhysicalModel<TestSystem, TestState, double>
    {
        public TestSystem System { get; } = new();

        public TestState InitialState => new(1d);

        public double Derivative(Quantity<Time> time, TestState state) => state.Value;
    }

    private sealed class TestStateSpace : IStateSpace<TestState, double>
    {
        public TestState AddScaled(TestState state, double derivative, double scale) =>
            new(state.Value + derivative * scale);

        public double Combine(ReadOnlySpan<(double Derivative, double Weight)> terms)
        {
            double result = 0d;
            foreach ((double derivative, double weight) in terms)
                result += derivative * weight;
            return result;
        }
    }
}
