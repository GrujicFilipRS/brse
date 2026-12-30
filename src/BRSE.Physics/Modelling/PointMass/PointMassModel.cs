using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

/**
 * Translational motion of a body whose acceleration is the net force divided by its mass.
 */
public sealed class PointMassModel<TSystem>
    : IPhysicalModel<TSystem, PointMassState, PointMassDerivative>
    where TSystem : IHasMass
{
    public TSystem System { get; }

    public PointMassState InitialState { get; }

    public IPhysicalEnvironment Environment { get; }

    public IReadOnlyList<IForce<TSystem, PointMassState>> Forces { get; }

    public PointMassModel(
        TSystem system,
        PointMassState initialState,
        IPhysicalEnvironment environment,
        IEnumerable<IForce<TSystem, PointMassState>> forces)
    {
        ArgumentNullException.ThrowIfNull(system);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(forces);

        if (!double.IsFinite(system.Mass.SIValue) || system.Mass.SIValue <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(system), "The mass must be finite and positive.");

        System = system;
        InitialState = initialState;
        Environment = environment;
        Forces = Array.AsReadOnly(forces.ToArray());
    }

    public PointMassDerivative Derivative(Quantity<Time> time, PointMassState state)
    {
        Quantity<Force> zero = new(0d, UnitsSI.Newton);
        Vector3<Force> netForce = new(zero, zero, zero);

        foreach (IForce<TSystem, PointMassState> force in Forces)
            netForce += force.Evaluate(System, state, Environment, time);

        return new(
            state.Velocity,
            new(
                Accelerate(netForce.X),
                Accelerate(netForce.Y),
                Accelerate(netForce.Z)));
    }

    private Quantity<Acceleration> Accelerate(Quantity<Force> force) =>
        QuantityOperations.Divide(force, System.Mass, UnitsSI.MetersPerSecondSquared);
}
