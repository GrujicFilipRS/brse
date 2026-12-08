using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IForce<TState>
    where TState : IPhysicalState
{
    Vector3<Force> Calculate(
        Quantity<Time> time,
        TState state);
}