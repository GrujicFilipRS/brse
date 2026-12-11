using BRSE.Physics.Modelling;
using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Mechanics;

public sealed class UniformGravitationalForce<TSystem, TState> : IForce<TSystem, TState>
    where TSystem : IHasMass
{
    public Vector3<Force> Evaluate(
        TSystem system,
        TState state,
        IPhysicalEnvironment environment,
        Quantity<Time> time)
    {
        if (environment is not IGravitationalEnvironment gravitationalEnvironment)
            throw new ArgumentException(
                "The environment must provide a gravitational field.",
                nameof(environment));

        Vector3<Acceleration> gravity = gravitationalEnvironment.GravitationalField;
        return Vector3Operations.Multiply(system.Mass, gravity, UnitsSI.Newton);
    }
}