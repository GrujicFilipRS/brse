using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct Mass : IQuantityKind
{
    public static Dimension Dimension => new(0, 1, 0, 0, 0, 0, 0);
}

public readonly struct Density : IQuantityKind
{
    public static Dimension Dimension => new(-3, 1, 0, 0, 0, 0, 0);
}

public readonly struct Force : IQuantityKind
{
    public static Dimension Dimension => new(1, 1, -2, 0, 0, 0, 0);
}

public readonly struct Torque : IQuantityKind
{
    public static Dimension Dimension => new(2, 1, -2, 0, 0, 0, 0);
}

public readonly struct Momentum : IQuantityKind
{
    public static Dimension Dimension => new(1, 1, -1, 0, 0, 0, 0);
}

public readonly struct Impulse : IQuantityKind
{
    public static Dimension Dimension => new(1, 1, -1, 0, 0, 0, 0);
}

public readonly struct Energy : IQuantityKind
{
    public static Dimension Dimension => new(2, 1, -2, 0, 0, 0, 0);
}

public readonly struct Power : IQuantityKind
{
    public static Dimension Dimension => new(2, 1, -3, 0, 0, 0, 0);
}

public readonly struct Pressure : IQuantityKind
{
    public static Dimension Dimension => new(-1, 1, -2, 0, 0, 0, 0);
}

public readonly struct MomentOfInertia : IQuantityKind
{
    public static Dimension Dimension => new(2, 1, 0, 0, 0, 0, 0);
}
