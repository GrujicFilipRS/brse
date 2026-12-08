namespace BRSE.Numerics.DifferentialEquations;

internal static class SolverProgression
{
    public static double ValidateDelta(double delta)
    {
        if (!double.IsFinite(delta) || delta == 0d)
            throw new ArgumentOutOfRangeException(nameof(delta), "Step size must be finite and non-zero.");

        return Math.Abs(delta);
    }

    public static TState Solve<TState, TDerivative>(
        IStepper<TState, TDerivative> stepper,
        double delta,
        IODE<TState, TDerivative> ode,
        IStateSpace<TState, TDerivative> stateSpace,
        double targetVariable)
    {
        TState state = ode.InitialState;
        double currentVariable = ode.InitialVariable;
        double direction = Math.Sign(targetVariable - currentVariable);

        while ((targetVariable - currentVariable) * direction > 0d)
        {
            double remaining = targetVariable - currentVariable;
            double stepSize = Math.Sign(remaining) * Math.Min(delta, Math.Abs(remaining));
            state = stepper.Step(ode, stateSpace, currentVariable, state, stepSize);

            currentVariable = Math.Abs(stepSize) >= Math.Abs(remaining)
                ? targetVariable
                : currentVariable + stepSize;
        }

        return state;
    }
}
