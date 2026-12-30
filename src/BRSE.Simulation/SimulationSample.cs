using BRSE.Physics.Units;

namespace BRSE.Simulation;

public readonly record struct SimulationSample<TState>(
    Quantity<Time> Time,
    TState State);