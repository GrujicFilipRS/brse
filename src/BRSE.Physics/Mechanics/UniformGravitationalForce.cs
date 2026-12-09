using BRSE.Physics.Modelling;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Mechanics;

public sealed class UniformGravitationalForce<TSystem, TState> : IForce<TSystem, TState>
    where TSystem : IPhysicalSystem
    where TState : IPhysicalState
{
    public Vector3<Force> Evaluate(
        TSystem system,
        TState state,
        IPhysicalEnvironment environment,
        Quantity<Time> time)
    {
        Vector3<Acceleration> gravity = environment.GravitationalField;

        return Vector3Operations.Multiply(system.Mass, gravity, UnitsSI.Newton);
    }
}