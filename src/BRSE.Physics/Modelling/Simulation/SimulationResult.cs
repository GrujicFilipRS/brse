namespace BRSE.Physics.Modelling;

public sealed class SimulationResult<TState>
{
    public IReadOnlyList<SimulationSample<TState>> Samples { get; }

    public SimulationSample<TState> InitialSample => Samples[0];

    public SimulationSample<TState> FinalSample => Samples[^1];

    public SimulationResult(
        IEnumerable<SimulationSample<TState>> samples)
    {
        ArgumentNullException.ThrowIfNull(samples);

        SimulationSample<TState>[] collection = samples.ToArray();

        if (collection.Length == 0)
            throw new ArgumentException(
                "A simulation result must contain at least one sample.",
                nameof(samples));

        Samples = Array.AsReadOnly(collection);
    }
}