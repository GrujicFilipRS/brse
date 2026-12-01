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

        for (double currentVariable = ode.InitialVariable; currentVariable < variable; currentVariable += Delta)
        {
            TState derivative = ode.Derivate(currentVariable, state);
            state += derivative * Delta;
        }

        return state;
    }
}