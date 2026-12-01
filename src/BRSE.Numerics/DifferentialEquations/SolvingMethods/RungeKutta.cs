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

        while (currentVariable < variable)
        {
            double remaining = variable - currentVariable;
            double step = Math.Min(Delta, remaining);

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

            currentVariable = step >= remaining
                ? variable
                : currentVariable + step;
        }

        return state;
    }
}