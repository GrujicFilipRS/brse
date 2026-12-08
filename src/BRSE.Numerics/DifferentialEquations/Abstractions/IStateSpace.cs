namespace BRSE.Numerics.DifferentialEquations;

public interface IStateSpace<TState, TDerivative>
{
    TState AddScaled(TState state, TDerivative derivative, double scale);

    TDerivative Combine(ReadOnlySpan<(TDerivative Derivative, double Weight)> terms);
}
