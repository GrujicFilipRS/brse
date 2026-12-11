using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IHasVolume : IPhysicalSystem
{
    Quantity<Volume> Volume { get; }
}
