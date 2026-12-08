using System.Numerics;

namespace BRSE.Numerics.DifferentialEquations;

public sealed class OperatorStateSpace<TState, TDerivative> : IStateSpace<TState, TDerivative>
    where TState : IAdditionOperators<TState, TDerivative, TState>
    where TDerivative :
        IAdditionOperators<TDerivative, TDerivative, TDerivative>,
        IMultiplyOperators<TDerivative, double, TDerivative>
{
    public TState AddScaled(TState state, TDerivative derivative, double scale)
    {
        return state + derivative * scale;
    }

    public TDerivative Combine(ReadOnlySpan<(TDerivative Derivative, double Weight)> terms)
    {
        if (terms.IsEmpty)
            throw new ArgumentException("At least one derivative term is required.", nameof(terms));

        TDerivative result = terms[0].Derivative * terms[0].Weight;
        for (int i = 1; i < terms.Length; i++)
            result += terms[i].Derivative * terms[i].Weight;

        return result;
    }
}
