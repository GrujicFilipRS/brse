/**
 * Represents a physical quantity kind, such as length, mass, time, etc.
 * Each quantity kind is associated with a specific dimension in the SI system.
 */

namespace BSRE.Physics.Units.Core;

public interface IQuantityKind
{
    static abstract Dimension Dimension { get; }
}