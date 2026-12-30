using BRSE.Numerics.DifferentialEquations;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public sealed class PointMassStateSpace : IStateSpace<PointMassState, PointMassDerivative>
{
    public PointMassState AddScaled(
        PointMassState state,
        PointMassDerivative derivative,
        double scale)
    {
        Quantity<Time> step = new(scale, UnitsSI.Second);

        return new(
            state.Position + Vector3Operations.Multiply(
                step, derivative.Velocity, UnitsSI.Meter),
            state.Velocity + Vector3Operations.Multiply(
                step, derivative.Acceleration, UnitsSI.MetersPerSecond));
    }

    public PointMassDerivative Combine(
        ReadOnlySpan<(PointMassDerivative Derivative, double Weight)> terms)
    {
        if (terms.IsEmpty)
            throw new ArgumentException("At least one derivative term is required.", nameof(terms));

        Vector3<Velocity> velocity = terms[0].Derivative.Velocity * terms[0].Weight;
        Vector3<Acceleration> acceleration = terms[0].Derivative.Acceleration * terms[0].Weight;

        for (int i = 1; i < terms.Length; i++)
        {
            velocity += terms[i].Derivative.Velocity * terms[i].Weight;
            acceleration += terms[i].Derivative.Acceleration * terms[i].Weight;
        }

        return new(velocity, acceleration);
    }
}
