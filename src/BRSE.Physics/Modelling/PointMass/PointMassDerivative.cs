using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public readonly record struct PointMassDerivative(
    Vector3<Velocity> Velocity,
    Vector3<Acceleration> Acceleration);
