using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct Dimensionless : IQuantityKind
{
    public static Dimension Dimension => Core.Dimension.Dimensionless;
}

public readonly struct Angle : IQuantityKind
{
    public static Dimension Dimension => Core.Dimension.Dimensionless;
}
