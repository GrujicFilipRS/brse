using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public class RK2<TState, TDerivative> :
    IStepper<TState, TDerivative>,
    ISolverMethod<TState, TDerivative>
{
    private double Delta { get; }

    public RK2(double delta = 0.01d)
    {
        Delta = SolverProgression.ValidateDelta(delta);
    }

    public TState Step(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable,
        TState state,
        double stepSize)
    {
        TDerivative k1 = ode.Derivate(variable, state);
        TState midpoint = stateSpace.AddScaled(state, k1, stepSize / 2d);
        TDerivative k2 = ode.Derivate(variable + stepSize / 2d, midpoint);
        return stateSpace.AddScaled(state, k2, stepSize);
    }

    public TState Solve(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable)
    {
        return SolverProgression.Solve(this, Delta, ode, stateSpace, variable);
    }
}

public class RK2<TState> :
    RK2<TState, TState>,
    ISolverMethod<TState>
    where TState :
        IAdditionOperators<TState, TState, TState>,
        IMultiplyOperators<TState, double, TState>
{
    public RK2(double delta = 0.01d) : base(delta)
    {
    }

    public TState Solve(IODE<TState> ode, double variable)
    {
        return base.Solve(
            ode,
            new OperatorStateSpace<TState, TState>(),
            variable);
    }
}
