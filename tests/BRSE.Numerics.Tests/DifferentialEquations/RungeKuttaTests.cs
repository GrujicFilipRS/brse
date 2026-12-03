using BRSE.Numerics.DifferentialEquations;
using System.Numerics;

namespace BRSE.Numerics.Tests.DifferentialEquations;

public class RungeKuttaTests
{
    [Fact]
    public void Solve_approximates_exponential_solution()
    {
        TestOde ode = new(1d, 0d, (_, state) => state);
        ISolverMethod<double> solver = new RungeKutta<double>(delta: 0.1d);

        double state = solver.Solve(ode, 1d);

        Assert.Equal(Math.E, state, 5);
    }

    [Fact]
    public void Solve_integrates_independent_variable_exactly_for_quadratic_solution()
    {
        TestOde ode = new(0d, 0d, (variable, _) => 2d * variable);
        RungeKutta<double> solver = new(delta: 0.1d);

        Assert.Equal(1d, solver.Solve(ode, 1d), 12);
    }

    [Fact]
    public void Solve_integrates_backwards_using_negative_steps()
    {
        TestOde ode = new(0d, 1d, (variable, _) => variable);
        RungeKutta<double> solver = new(delta: 0.25d);

        Assert.Equal(-0.42d, solver.Solve(ode, 0.4d), 12);
    }

    [Fact]
    public void Solve_returns_initial_state_without_derivative_calls_when_target_equals_initial_variable()
    {
        int derivativeCalls = 0;
        TestOde ode = new(1d, 1d, (_, _) =>
        {
            derivativeCalls++;
            return 1d;
        });
        RungeKutta<double> solver = new();

        Assert.Equal(1d, solver.Solve(ode, 1d));
        Assert.Equal(0, derivativeCalls);
    }

    [Fact]
    public void Solve_uses_default_step_size()
    {
        TestOde ode = new(0d, 0d, (_, _) => 1d);
        RungeKutta<double> solver = new();

        Assert.Equal(0.01d, solver.Solve(ode, 0.01d), 12);
    }

    [Fact]
    public void Solve_models_second_order_ivp_as_coupled_first_order_system()
    {
        SecondOrderOde ode = new(initialPosition: 1d, initialVelocity: 0d);
        RungeKutta<TwoComponentState> solver = new(delta: 0.1d);

        TwoComponentState state = solver.Solve(ode, 0.3d);

        Assert.Equal(Math.Cos(0.3d), state.First, 5);
        Assert.Equal(-Math.Sin(0.3d), state.Second, 5);
    }

    [Fact]
    public void Solve_models_third_order_ivp_as_coupled_first_order_system()
    {
        ThirdOrderOde ode = new(
            initialPosition: 0d,
            initialVelocity: 0d,
            initialAcceleration: 0d);
        RungeKutta<ThreeComponentState> solver = new(delta: 0.25d);

        ThreeComponentState state = solver.Solve(ode, 0.75d);

        Assert.Equal(0.0703125d, state.Position, 12);
        Assert.Equal(0.28125d, state.Velocity, 12);
        Assert.Equal(0.75d, state.Acceleration, 12);
    }

    private sealed class TestOde(
        double initialState,
        double initialVariable,
        Func<double, double, double> derivative) : IODE<double>
    {
        public double InitialState { get; } = initialState;
        public double InitialVariable { get; } = initialVariable;

        public double Derivate(double variable, double state) =>
            derivative(variable, state);
    }

    private sealed class SecondOrderOde(
        double initialPosition,
        double initialVelocity) : IODE<TwoComponentState>
    {
        public TwoComponentState InitialState { get; } =
            new(initialPosition, initialVelocity);
        public double InitialVariable => 0d;

        public TwoComponentState Derivate(
            double variable,
            TwoComponentState state) =>
            new(state.Second, -state.First);
    }

    private sealed class ThirdOrderOde(
        double initialPosition,
        double initialVelocity,
        double initialAcceleration) : IODE<ThreeComponentState>
    {
        public ThreeComponentState InitialState { get; } =
            new(initialPosition, initialVelocity, initialAcceleration);
        public double InitialVariable => 0d;

        public ThreeComponentState Derivate(
            double variable,
            ThreeComponentState state) =>
            new(state.Velocity, state.Acceleration, 1d);
    }

    private readonly record struct TwoComponentState(
        double First,
        double Second) :
        IAdditionOperators<TwoComponentState, TwoComponentState, TwoComponentState>,
        IMultiplyOperators<TwoComponentState, double, TwoComponentState>,
        IDivisionOperators<TwoComponentState, double, TwoComponentState>
    {
        public static TwoComponentState operator +(
            TwoComponentState left,
            TwoComponentState right) =>
            new(left.First + right.First, left.Second + right.Second);

        public static TwoComponentState operator *(
            TwoComponentState state,
            double scalar) =>
            new(state.First * scalar, state.Second * scalar);

        public static TwoComponentState operator /(
            TwoComponentState state,
            double scalar) =>
            new(state.First / scalar, state.Second / scalar);
    }

    private readonly record struct ThreeComponentState(
        double Position,
        double Velocity,
        double Acceleration) :
        IAdditionOperators<ThreeComponentState, ThreeComponentState, ThreeComponentState>,
        IMultiplyOperators<ThreeComponentState, double, ThreeComponentState>,
        IDivisionOperators<ThreeComponentState, double, ThreeComponentState>
    {
        public static ThreeComponentState operator +(
            ThreeComponentState left,
            ThreeComponentState right) =>
            new(
                left.Position + right.Position,
                left.Velocity + right.Velocity,
                left.Acceleration + right.Acceleration);

        public static ThreeComponentState operator *(
            ThreeComponentState state,
            double scalar) =>
            new(
                state.Position * scalar,
                state.Velocity * scalar,
                state.Acceleration * scalar);

        public static ThreeComponentState operator /(
            ThreeComponentState state,
            double scalar) =>
            new(
                state.Position / scalar,
                state.Velocity / scalar,
                state.Acceleration / scalar);
    }
}
