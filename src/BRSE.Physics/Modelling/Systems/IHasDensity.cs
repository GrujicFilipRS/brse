using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasDensity : IPhysicalSystem
{
    Quantity<Density> Density { get; }
}
