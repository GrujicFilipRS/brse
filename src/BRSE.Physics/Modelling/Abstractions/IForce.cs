using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IForce<TSystem, TState>
    where TSystem : IPhysicalSystem
    where TState : IPhysicalState
{
    Vector3<Force> Evaluate(
        TSystem system,
        TState state,
        IPhysicalEnvironment environment,
        Quantity<Time> time);
}