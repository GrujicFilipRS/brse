using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IPhysicalEnvironment
{
    Vector3<Acceleration> GravitationalField { get; }
}