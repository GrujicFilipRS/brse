namespace BRSE.Numerics.Integration;

public interface IIntegralSolver
{
    double Solve(Integral integral);
}