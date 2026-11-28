using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public readonly struct ComplexRootResult
{
    public Complex Root { get; init; }
    public double Residual { get; init; }
    public int Iterations { get; init; }
    public bool Converged { get; init; }
}