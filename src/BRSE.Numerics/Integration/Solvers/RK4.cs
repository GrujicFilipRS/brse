using BRSE.Numerics.DifferentialEquations;

namespace BRSE.Numerics.Integration;

public class RungeKuttaIntegration : IIntegralSolver
{
    private readonly double _delta;

    public RungeKuttaIntegration(double delta = 0.01d)
    {
        _delta = delta;
    }

    public double Solve(Integral integral)
    {
        bool reverse = integral.LowerBound > integral.UpperBound;
        Integral normalizedIntegral = reverse
            ? new Integral(integral.UpperBound, integral.LowerBound, integral.Function)
            : integral;
        IntegralODE ode = new(normalizedIntegral);

        RungeKutta<double> rk4 = new(_delta);
        double result = rk4.Solve(ode, normalizedIntegral.UpperBound);
        return reverse ? -result : result;
    }

    private class IntegralODE : IODE<double>
    {
        private readonly Integral _integral;

        public double InitialState => 0.0d;
        public double InitialVariable => _integral.LowerBound;

        public IntegralODE(Integral integral)
        {
            _integral = integral;
        }

        public double Derivate(double variable, double _)
            => _integral.Function(variable);
    }
}