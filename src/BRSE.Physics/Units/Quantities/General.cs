using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct Frequency : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, -1, 0, 0, 0, 0);
}
