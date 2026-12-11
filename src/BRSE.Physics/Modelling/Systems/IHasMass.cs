using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasMass : IPhysicalSystem
{
    Quantity<Mass> Mass { get; }
}
