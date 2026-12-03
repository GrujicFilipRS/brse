using BRSE.Numerics.DifferentialEquations;

namespace BRSE.Numerics.Tests.DifferentialEquations;

public class RK2Tests
{
    [Fact]
    public void Solve_uses_midpoint_slope()
    {
        TestOde ode = new(1d, 0d, (_, state) => state);
        RK2<double> solver = new(delta: 0.2d);

        Assert.Equal(1.22d, solver.Solve(ode, 0.2d), 12);
    }

    [Fact]
    public void Solve_integrates_independent_variable_exactly_with_final_partial_step()
    {
        TestOde ode = new(0d, 1.1d, (variable, _) => variable);
        RK2<double> solver = new(delta: 0.5d);

        Assert.Equal(1.395d, solver.Solve(ode, 2d), 12);
    }

    [Fact]
    public void Solve_integrates_backwards_using_negative_steps()
    {
        TestOde ode = new(0d, 1d, (variable, _) => variable);
        RK2<double> solver = new(delta: 0.25d);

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
        RK2<double> solver = new();

        Assert.Equal(1d, solver.Solve(ode, 1d));
        Assert.Equal(0, derivativeCalls);
    }

    [Fact]
    public void Solve_uses_default_step_size()
    {
        TestOde ode = new(0d, 0d, (_, _) => 1d);
        RK2<double> solver = new();

        Assert.Equal(0.01d, solver.Solve(ode, 0.01d), 12);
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
}
