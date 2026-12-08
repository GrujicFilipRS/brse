namespace BRSE.Physics.Modelling;

public sealed class Simulation<TSystem, TState, TDerivative>
    where TSystem : IPhysicalSystem
    where TState : IPhysicalState
{
    public IPhysicalModel<TSystem, TState, TDerivative> Model { get; }

    public SimulationSettings Settings { get; }

    public Simulation(
        IPhysicalModel<TSystem, TState, TDerivative> model,
        SimulationSettings settings)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public SimulationResult<TState> Run()
    {
        // TODO: Numerical solver integration will be implemented here.
        throw new NotImplementedException();
    }
}