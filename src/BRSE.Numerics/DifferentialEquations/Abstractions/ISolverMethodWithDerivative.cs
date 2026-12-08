namespace BRSE.Numerics.DifferentialEquations;

public interface ISolverMethod<TState, TDerivative>
{
    TState Solve(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable);
}
