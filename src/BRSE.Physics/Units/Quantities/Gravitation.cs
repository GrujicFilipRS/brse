using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct GravitationalPotential : IQuantityKind
{
    public static Dimension Dimension => new(2, 0, -2, 0, 0, 0, 0);
}

public readonly struct GravitationalConstant : IQuantityKind
{
    public static Dimension Dimension => new(3, -1, -2, 0, 0, 0, 0);
}
