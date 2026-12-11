using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasDensity
{
    Quantity<Density> Density { get; }
}
