using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public class ForwardEulerMethod<TState> : ISolverMethod<TState>
    where TState :
        IAdditionOperators<TState, TState, TState>,
        IMultiplyOperators<TState, double, TState>
{
    private double Delta { get; }

    public ForwardEulerMethod(double delta = 0.01)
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

            TState derivative = ode.Derivate(currentVariable, state);
            state += derivative * step;

            currentVariable = stepSize >= Math.Abs(remaining)
                ? variable
                : currentVariable + step;
        }

        return state;
    }
}