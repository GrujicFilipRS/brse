using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasPressure : IPhysicalEnvironment
{
    Quantity<Pressure> Pressure { get; }
}
