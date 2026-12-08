using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public sealed class SimulationSettings
{
    public Quantity<Time> Duration { get; init; }

    public Quantity<Time> StepSize { get; init; }

    public Quantity<Time> OutputInterval { get; init; }

    public bool IncludeInitialState { get; init; } = true;

    public SimulationSettings(
        Quantity<Time> duration,
        Quantity<Time> stepSize,
        Quantity<Time>? outputInterval = null)
    {
        if (duration.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(duration));

        if (stepSize.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(stepSize));

        Duration = duration;
        StepSize = stepSize;
        OutputInterval = outputInterval ?? stepSize;
    }
}