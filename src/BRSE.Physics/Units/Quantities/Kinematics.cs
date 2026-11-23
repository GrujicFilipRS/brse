using BSRE.Physics.Units.Core;

namespace BSRE.Physics.Units.Quantities;

public readonly struct Length : IQuantityKind
{
    public static Dimension Dimension => new(1, 0, 0, 0, 0, 0, 0);
}

public readonly struct Area : IQuantityKind
{
    public static Dimension Dimension => new(2, 0, 0, 0, 0, 0, 0);
}

public readonly struct Volume : IQuantityKind
{
    public static Dimension Dimension => new(3, 0, 0, 0, 0, 0, 0);
}

public readonly struct Time : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, 1, 0, 0, 0, 0);
}

public readonly struct Velocity : IQuantityKind
{
    public static Dimension Dimension => new(1, 0, -1, 0, 0, 0, 0);
}

public readonly struct Acceleration : IQuantityKind
{
    public static Dimension Dimension => new(1, 0, -2, 0, 0, 0, 0);
}

public readonly struct Jerk : IQuantityKind
{
    public static Dimension Dimension => new(1, 0, -3, 0, 0, 0, 0);
}

public readonly struct AngularVelocity : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, -1, 0, 0, 0, 0);
}

public readonly struct AngularAcceleration : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, -2, 0, 0, 0, 0);
}
