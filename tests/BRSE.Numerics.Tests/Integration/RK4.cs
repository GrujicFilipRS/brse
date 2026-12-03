using BRSE.Numerics.Integration;

public class RK4IntegrationTests
{
    [Fact]
    public void Solve_IntegralOfX_Success()
    {
        Integral integral = new(
            lowerBound: -0.4d,
            upperBound: 0.45d,
            function: x => 3 * Math.Pow(x, 3) - 5 * Math.Pow(x, 2) + 1
        );

        RungeKuttaIntegration solver = new();
        double result = solver.Solve(integral);

        double expected = 0.6030130d;
        double tolerance = 1e-4;

        Assert.InRange(result, expected - tolerance, expected + tolerance);
    }

    [Fact]
    public void Solve_integrates_negative_function_as_negative_area_and_handles_partial_step()
    {
        Integral integral = new(
            lowerBound: 0.1d,
            upperBound: 1d,
            function: _ => -2.5d);
        RungeKuttaIntegration solver = new(delta: 0.4d);

        double result = solver.Solve(integral);

        Assert.Equal(-2.25d, result, 12);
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
        RungeKuttaIntegration solver = new();

        double result = solver.Solve(integral);

        Assert.Equal(0d, result);
        Assert.Equal(0, evaluations);
    }

    [Fact]
    public void Solve_negates_result_when_bounds_are_reversed()
    {
        Integral integral = new(
            lowerBound: 2d,
            upperBound: 0d,
            function: x => 2d * x + 1d);
        RungeKuttaIntegration solver = new(delta: 0.3d);

        double result = solver.Solve(integral);

        Assert.Equal(-6d, result, 12);
    }
}