using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasGravitationalField : IPhysicalEnvironment
{
    Vector3<Acceleration> GravitationalField { get; }
}
