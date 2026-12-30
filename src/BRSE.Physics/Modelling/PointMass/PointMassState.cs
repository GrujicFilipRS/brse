using BRSE.Physics.Structures;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public readonly record struct PointMassState(
    Vector3<Length> Position,
    Vector3<Velocity> Velocity) : IPhysicalState;
