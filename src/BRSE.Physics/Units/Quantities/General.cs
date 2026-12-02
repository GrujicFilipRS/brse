namespace BRSE.Physics.Units;

public readonly struct Frequency : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, -1, 0, 0, 0, 0);
}
