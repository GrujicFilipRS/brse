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
        if (!double.IsFinite(duration.SIValue) || duration.SIValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(duration));

        if (!double.IsFinite(stepSize.SIValue) || stepSize.SIValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(stepSize));

        Quantity<Time> resolvedOutputInterval = outputInterval ?? stepSize;
        if (!double.IsFinite(resolvedOutputInterval.SIValue)
            || resolvedOutputInterval.SIValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(outputInterval));

        Duration = duration;
        StepSize = stepSize;
        OutputInterval = resolvedOutputInterval;
    }
}