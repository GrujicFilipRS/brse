namespace BRSE.Numerics.DifferentialEquations;

public interface IODE<TState, TDerivative>
{
    TState InitialState { get; }
    double InitialVariable { get; }

    TDerivative Derivate(double variable, TState state);
}
