namespace BRSE.Numerics.DifferentialEquations;

public interface IStepper<TState, TDerivative>
{
    TState Step(
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double variable,
        TState state,
        double stepSize);
}
