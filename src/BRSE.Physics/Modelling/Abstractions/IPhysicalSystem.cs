using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IPhysicalSystem
{
    Quantity<Mass> Mass { get; }
}