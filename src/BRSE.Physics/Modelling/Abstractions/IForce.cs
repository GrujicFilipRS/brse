using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IForce<TSystem, TState>
{
    Vector3<Force> Evaluate(
        TSystem system,
        TState state,
        IPhysicalEnvironment environment,
        Quantity<Time> time);
}