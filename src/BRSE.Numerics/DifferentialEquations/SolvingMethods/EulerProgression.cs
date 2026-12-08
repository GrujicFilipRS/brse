using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public class ForwardEulerMethod<TState, TDerivative> :
    IStepper<TState, TDerivative>,
    ISolverMethod<TState, TDerivative>
{
    private double Delta { get; }

    public ForwardEulerMethod(double delta = 0.01d)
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
        TDerivative derivative = ode.Derivate(variable, state);
        return stateSpace.AddScaled(state, derivative, stepSize);
    }

    public TState Solve(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable)
    {
        return SolverProgression.Solve(this, Delta, ode, stateSpace, variable);
    }
}

public class ForwardEulerMethod<TState> :
    ForwardEulerMethod<TState, TState>,
    ISolverMethod<TState>
    where TState :
        IAdditionOperators<TState, TState, TState>,
        IMultiplyOperators<TState, double, TState>
{
    public ForwardEulerMethod(double delta = 0.01d) : base(delta)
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
