using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasMomentOfInertia : IPhysicalSystem
{
    Quantity<MomentOfInertia> MomentOfInertia { get; }
}
