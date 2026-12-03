using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public class RungeKutta<TState> : ISolverMethod<TState>
    where TState :
        IAdditionOperators<TState, TState, TState>,
        IMultiplyOperators<TState, double, TState>,
        IDivisionOperators<TState, double, TState>
{
    private double Delta { get; }

    public RungeKutta(double delta = 0.01)
    {
        Delta = delta;
    }

    public TState Solve(IODE<TState> ode, double variable)
    {
        TState state = ode.InitialState;
        double currentVariable = ode.InitialVariable;
        double direction = variable > currentVariable ? 1d : variable < currentVariable ? -1d : 0d;

        while ((variable - currentVariable) * direction > 0d)
        {
            double remaining = variable - currentVariable;
            double stepSize = Math.Min(Math.Abs(Delta), Math.Abs(remaining));
            double step = Math.Sign(remaining) * stepSize;

            TState k1 = ode.Derivate(currentVariable, state);

            TState k2 = ode.Derivate(
                currentVariable + step / 2,
                state + k1 * (step / 2));

            TState k3 = ode.Derivate(
                currentVariable + step / 2,
                state + k2 * (step / 2));

            TState k4 = ode.Derivate(
                currentVariable + step,
                state + k3 * step);

            state += (k1 + k2 * 2 + k3 * 2 + k4) * (step / 6);

            currentVariable = stepSize >= Math.Abs(remaining)
                ? variable
                : currentVariable + step;
        }

        return state;
    }
}