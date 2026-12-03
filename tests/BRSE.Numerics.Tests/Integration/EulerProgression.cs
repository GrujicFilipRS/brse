using BRSE.Numerics.Integration;

namespace BRSE.Numerics.Tests.Integration;

public class EulerProgressionIntegrationTests
{
    [Fact]
    public void Solve_uses_left_endpoint_values()
    {
        Integral integral = new(
            lowerBound: 0d,
            upperBound: 1d,
            function: x => x);
        ForwardEulerIntegration solver = new(delta: 0.25d);

        Assert.Equal(0.375d, solver.Solve(integral), 12);
    }

    [Fact]
    public void Solve_integrates_negative_function_as_negative_area_and_handles_partial_step()
    {
        Integral integral = new(
            lowerBound: 0.1d,
            upperBound: 1d,
            function: _ => -2.5d);
        ForwardEulerIntegration solver = new(delta: 0.4d);

        Assert.Equal(-2.25d, solver.Solve(integral), 12);
    }

    [Fact]
    public void Solve_returns_zero_without_evaluating_function_for_zero_width_interval()
    {
        int evaluations = 0;
        Integral integral = new(
            lowerBound: 1.25d,
            upperBound: 1.25d,
            function: _ =>
            {
                evaluations++;
                return 1d;
            });
        ForwardEulerIntegration solver = new();

        Assert.Equal(0d, solver.Solve(integral));
        Assert.Equal(0, evaluations);
    }

    [Fact]
    public void Solve_negates_result_when_bounds_are_reversed()
    {
        Integral integral = new(
            lowerBound: 3d,
            upperBound: 0d,
            function: _ => 2d);
        ForwardEulerIntegration solver = new(delta: 0.8d);

        Assert.Equal(-6d, solver.Solve(integral), 12);
    }
}
