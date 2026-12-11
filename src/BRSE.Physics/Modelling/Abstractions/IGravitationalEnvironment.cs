using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IGravitationalEnvironment : IPhysicalEnvironment
{
    Vector3<Acceleration> GravitationalField { get; }
}
