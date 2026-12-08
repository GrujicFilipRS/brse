using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public readonly record struct SimulationSample<TState>(
    Quantity<Time> Time,
    TState State);