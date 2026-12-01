namespace BRSE.Numerics.DifferentialEquations;

public interface ISolverMethod<TState>
{
    TState Solve(IODE<TState> ode, double t);
}