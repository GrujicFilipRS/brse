using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct DynamicViscosity : IQuantityKind
{
    public static Dimension Dimension => new(-1, 1, -1, 0, 0, 0, 0);
}

public readonly struct KinematicViscosity : IQuantityKind
{
    public static Dimension Dimension => new(2, 0, -1, 0, 0, 0, 0);
}