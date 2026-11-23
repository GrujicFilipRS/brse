using BSRE.Physics.Units.Core;
using BSRE.Physics.Units.Quantities;

namespace BRSE.Physics.Tests.Units;

public class QuantityKindDimensionTests
{
    public static IEnumerable<object[]> QuantityKinds =>
    [
        [nameof(Length), Length.Dimension, new Dimension(1, 0, 0, 0, 0, 0, 0)],
        [nameof(Area), Area.Dimension, new Dimension(2, 0, 0, 0, 0, 0, 0)],
        [nameof(Volume), Volume.Dimension, new Dimension(3, 0, 0, 0, 0, 0, 0)],
        [nameof(Time), Time.Dimension, new Dimension(0, 0, 1, 0, 0, 0, 0)],
        [nameof(Velocity), Velocity.Dimension, new Dimension(1, 0, -1, 0, 0, 0, 0)],
        [nameof(Acceleration), Acceleration.Dimension, new Dimension(1, 0, -2, 0, 0, 0, 0)],
        [nameof(Jerk), Jerk.Dimension, new Dimension(1, 0, -3, 0, 0, 0, 0)],
        [nameof(AngularVelocity), AngularVelocity.Dimension, new Dimension(0, 0, -1, 0, 0, 0, 0)],
        [nameof(AngularAcceleration), AngularAcceleration.Dimension, new Dimension(0, 0, -2, 0, 0, 0, 0)],
        [nameof(Mass), Mass.Dimension, new Dimension(0, 1, 0, 0, 0, 0, 0)],
        [nameof(Density), Density.Dimension, new Dimension(-3, 1, 0, 0, 0, 0, 0)],
        [nameof(Force), Force.Dimension, new Dimension(1, 1, -2, 0, 0, 0, 0)],
        [nameof(Torque), Torque.Dimension, new Dimension(2, 1, -2, 0, 0, 0, 0)],
        [nameof(Momentum), Momentum.Dimension, new Dimension(1, 1, -1, 0, 0, 0, 0)],
        [nameof(Impulse), Impulse.Dimension, new Dimension(1, 1, -1, 0, 0, 0, 0)],
        [nameof(Energy), Energy.Dimension, new Dimension(2, 1, -2, 0, 0, 0, 0)],
        [nameof(Power), Power.Dimension, new Dimension(2, 1, -3, 0, 0, 0, 0)],
        [nameof(Pressure), Pressure.Dimension, new Dimension(-1, 1, -2, 0, 0, 0, 0)],
        [nameof(MomentOfInertia), MomentOfInertia.Dimension, new Dimension(2, 1, 0, 0, 0, 0, 0)],
        [nameof(DynamicViscosity), DynamicViscosity.Dimension, new Dimension(-1, 1, -1, 0, 0, 0, 0)],
        [nameof(KinematicViscosity), KinematicViscosity.Dimension, new Dimension(2, 0, -1, 0, 0, 0, 0)],
        [nameof(Frequency), Frequency.Dimension, new Dimension(0, 0, -1, 0, 0, 0, 0)],
        [nameof(Temperature), Temperature.Dimension, new Dimension(0, 0, 0, 0, 1, 0, 0)],
        [nameof(SpecificHeatCapacity), SpecificHeatCapacity.Dimension, new Dimension(2, 0, -2, 0, -1, 0, 0)],
        [nameof(ThermalConductivity), ThermalConductivity.Dimension, new Dimension(1, 1, -3, 0, -1, 0, 0)],
        [nameof(GravitationalPotential), GravitationalPotential.Dimension, new Dimension(2, 0, -2, 0, 0, 0, 0)],
        [nameof(GravitationalConstant), GravitationalConstant.Dimension, new Dimension(3, -1, -2, 0, 0, 0, 0)],
        [nameof(Dimensionless), Dimensionless.Dimension, BSRE.Physics.Units.Core.Dimension.Dimensionless],
        [nameof(Angle), Angle.Dimension, BSRE.Physics.Units.Core.Dimension.Dimensionless]
    ];

    [Theory]
    [MemberData(nameof(QuantityKinds))]
    public void Dimension_matches_the_quantity_kind(string name, Dimension actual, Dimension expected)
    {
        Assert.True(
            expected == actual,
            $"{name} has dimension {actual}; expected {expected}.");
    }
}
