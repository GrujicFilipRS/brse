using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public class RungeKutta<TState, TDerivative> :
    IStepper<TState, TDerivative>,
    ISolverMethod<TState, TDerivative>
{
    private double Delta { get; }

    public RungeKutta(double delta = 0.01d)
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
        TState state2 = stateSpace.AddScaled(state, k1, stepSize / 2d);
        TDerivative k2 = ode.Derivate(variable + stepSize / 2d, state2);
        TState state3 = stateSpace.AddScaled(state, k2, stepSize / 2d);
        TDerivative k3 = ode.Derivate(variable + stepSize / 2d, state3);
        TState state4 = stateSpace.AddScaled(state, k3, stepSize);
        TDerivative k4 = ode.Derivate(variable + stepSize, state4);

        (TDerivative Derivative, double Weight)[] terms =
        [
            (k1, 1d / 6d),
            (k2, 1d / 3d),
            (k3, 1d / 3d),
            (k4, 1d / 6d)
        ];
        return stateSpace.AddScaled(state, stateSpace.Combine(terms), stepSize);
    }

    public TState Solve(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable)
    {
        return SolverProgression.Solve(this, Delta, ode, stateSpace, variable);
    }
}

public class RungeKutta<TState> :
    RungeKutta<TState, TState>,
    ISolverMethod<TState>
    where TState :
        IAdditionOperators<TState, TState, TState>,
        IMultiplyOperators<TState, double, TState>
{
    public RungeKutta(double delta = 0.01d) : base(delta)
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
