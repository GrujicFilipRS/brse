using BRSE.Numerics.DifferentialEquations;

namespace BRSE.Numerics.Tests.DifferentialEquations;

public class ForwardEulerMethodTests
{
    [Fact]
    public void Solve_approximates_solution_for_square_ode()
    {
        TestOde ode = new(1d, 0d, (_, state) => state * state);
        ForwardEulerMethod<double> solver = new(delta: 0.0001d);

        Assert.Equal(1d, ode.InitialState);
        Assert.Equal(0d, ode.InitialVariable);
        Assert.Equal(1d, ode.Derivate(ode.InitialVariable, ode.InitialState));
        Assert.Equal(2d, solver.Solve(ode, 0.5d), 3);
    }

    [Fact]
    public void Solve_uses_current_variable_and_updated_state_for_each_step()
    {
        TestOde ode = new(1d, 2d, (variable, state) => variable + state);
        ForwardEulerMethod<double> solver = new(delta: 0.25d);

        Assert.Equal(2.75d, solver.Solve(ode, 2.5d));
    }

    [Theory]
    [InlineData(1d)]
    [InlineData(0.5d)]
    public void Solve_returns_initial_state_when_target_is_not_after_initial_variable(double target)
    {
        int derivativeCalls = 0;
        TestOde ode = new(1d, 1d, (_, _) =>
        {
            derivativeCalls++;
            return 1d;
        });
        ForwardEulerMethod<double> solver = new();

        Assert.Equal(1d, solver.Solve(ode, target));
        Assert.Equal(0, derivativeCalls);
    }

    [Fact]
    public void Solve_uses_default_step_size()
    {
        TestOde ode = new(0d, 0d, (_, _) => 1d);
        ForwardEulerMethod<double> solver = new();

        Assert.Equal(0.01d, solver.Solve(ode, 0.01d), 12);
    }

    private sealed class TestOde(
        double initialState,
        double initialVariable,
        Func<double, double, double> derivative) : IODE<double>
    {
        public double InitialState { get; } = initialState;
        public double InitialVariable { get; } = initialVariable;

        public double Derivate(double variable, double state) => derivative(variable, state);
    }
}
