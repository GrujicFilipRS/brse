namespace BRSE.Numerics.DifferentialEquations;

public interface IODE<TState>
{
    TState InitialState { get; }
    double InitialVariable { get; }

    TState Derivate(double variable, TState state);
}