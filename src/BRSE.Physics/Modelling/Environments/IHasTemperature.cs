using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasTemperature : IPhysicalEnvironment
{
    Quantity<Temperature> Temperature { get; }
}
