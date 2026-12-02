namespace BRSE.Physics.Units;

public readonly struct Temperature : IQuantityKind
{
    public static Dimension Dimension => new(0, 0, 0, 0, 1, 0, 0);
}

public readonly struct SpecificHeatCapacity : IQuantityKind
{
    public static Dimension Dimension => new(2, 0, -2, 0, -1, 0, 0);
}

public readonly struct ThermalConductivity : IQuantityKind
{
    public static Dimension Dimension => new(1, 1, -3, 0, -1, 0, 0);
}
