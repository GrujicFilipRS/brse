using BRSE.Numerics.DifferentialEquations;

namespace BRSE.Numerics.Tests.DifferentialEquations;

public class StateSpaceStepperTests
{
    [Fact]
    public void Euler_step_advances_a_distinct_state_and_derivative_from_the_supplied_point()
    {
        DistinctTypeOde ode = new();
        IStepper<Position, double> stepper = new ForwardEulerMethod<Position, double>();
        IStateSpace<Position, double> stateSpace = new PositionStateSpace();

        Position result = stepper.Step(ode, stateSpace, variable: 3d, state: new(4d), stepSize: 0.5d);

        Assert.Equal(3d, ode.LastVariable);
        Assert.Equal(4d, ode.LastState.Value);
        Assert.Equal(6d, result.Value);
    }

    [Fact]
    public void RungeKutta_step_uses_four_derivatives_and_advances_from_supplied_state()
    {
        DistinctTypeOde ode = new();
        IStepper<Position, double> stepper = new RungeKutta<Position, double>();

        Position result = stepper.Step(
            ode,
            new PositionStateSpace(),
            variable: 2d,
            state: new Position(1d),
            stepSize: 0.1d);

        Assert.Equal(4, ode.DerivativeCalls);
        Assert.Equal(2.1d, ode.LastVariable, 10);
        Assert.Equal(1d + 0.1d + 0.005d + 0.00016666666666666666d + 0.000004166666666666667d, result.Value, 12);
    }

    [Fact]
    public void Distinct_type_solver_integrates_forward_and_backward()
    {
        DistinctTypeOde forwardOde = new();
        RungeKutta<Position, double> solver = new(delta: 0.1d);
        IStateSpace<Position, double> stateSpace = new PositionStateSpace();

        Position forward = solver.Solve(forwardOde, stateSpace, 1d);
        Position backward = solver.Solve(
            new DistinctTypeOde(initialState: new Position(Math.E), initialVariable: 1d),
            stateSpace,
            0d);

        Assert.Equal(Math.E, forward.Value, 5);
        Assert.Equal(1d, backward.Value, 5);
    }

    [Fact]
    public void Same_type_solver_is_a_stepper_and_rejects_zero_step_size()
    {
        RungeKutta<double> solver = new(delta: 0.1d);
        IStepper<double, double> stepper = solver;
        TestOde ode = new();

        Assert.Equal(1.1051708333333334d,
            stepper.Step(ode, new OperatorStateSpace<double, double>(), 0d, 1d, 0.1d),
            12);
        Assert.Throws<ArgumentOutOfRangeException>(() => new ForwardEulerMethod<double>(0d));
    }

    private readonly record struct Position(double Value);

    private sealed class PositionStateSpace : IStateSpace<Position, double>
    {
        public Position AddScaled(Position state, double derivative, double scale) =>
            new(state.Value + derivative * scale);

        public double Combine(ReadOnlySpan<(double Derivative, double Weight)> terms)
        {
            double result = 0d;
            foreach ((double derivative, double weight) in terms)
                result += derivative * weight;
            return result;
        }
    }

    private sealed class DistinctTypeOde(
        Position? initialState = null,
        double initialVariable = 0d) : IODE<Position, double>
    {
        public Position InitialState { get; } = initialState ?? new Position(1d);
        public double InitialVariable { get; } = initialVariable;
        public int DerivativeCalls { get; private set; }
        public double LastVariable { get; private set; }
        public Position LastState { get; private set; }

        public double Derivate(double variable, Position state)
        {
            DerivativeCalls++;
            LastVariable = variable;
            LastState = state;
            return state.Value;
        }
    }

    private sealed class TestOde : IODE<double>
    {
        public double InitialState => 1d;
        public double InitialVariable => 0d;
        public double Derivate(double variable, double state) => state;
    }
}
