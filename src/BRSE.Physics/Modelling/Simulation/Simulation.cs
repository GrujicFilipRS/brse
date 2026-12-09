using BRSE.Numerics.DifferentialEquations;
using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public sealed class Simulation<TSystem, TState, TDerivative>
    where TSystem : IPhysicalSystem
    where TState : IPhysicalState
{
    public IPhysicalModel<TSystem, TState, TDerivative> Model { get; }

    public SimulationSettings Settings { get; }

    private readonly IStateSpace<TState, TDerivative> _stateSpace;
    private readonly IStepper<TState, TDerivative> _stepper;

    public Simulation(
        IPhysicalModel<TSystem, TState, TDerivative> model,
        SimulationSettings settings,
        IStateSpace<TState, TDerivative> stateSpace,
        IStepper<TState, TDerivative>? stepper = null)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _stateSpace = stateSpace ?? throw new ArgumentNullException(nameof(stateSpace));
        _stepper = stepper ?? new RungeKutta<TState, TDerivative>();
    }

    public SimulationResult<TState> Run()
    {
        List<SimulationSample<TState>> samples = [];
        TState state = Model.InitialState;
        double duration = Settings.Duration.SIValue;
        double stepSize = Settings.StepSize.SIValue;
        double outputInterval = Settings.OutputInterval.SIValue;

        if (Settings.IncludeInitialState)
            samples.Add(new SimulationSample<TState>(
                Quantity<Time>.FromSI(0d, UnitsSI.Second),
                state));

        ModelOde ode = new(Model);
        double currentTime = 0d;
        double nextSampleTime = Math.Min(outputInterval, duration);

        while (currentTime < duration)
        {
            double targetTime = nextSampleTime;
            double remainingTime = targetTime - currentTime;
            double step = Math.Min(stepSize, remainingTime);
            double nextTime = step >= remainingTime
                ? targetTime
                : currentTime + step;

            if (nextTime <= currentTime)
                throw new InvalidOperationException(
                    "The step size is too small to advance the simulation time.");

            state = _stepper.Step(ode, _stateSpace, currentTime, state, step);
            currentTime = nextTime;

            if (currentTime >= targetTime)
            {
                samples.Add(new SimulationSample<TState>(
                    Quantity<Time>.FromSI(targetTime, UnitsSI.Second),
                    state));

                if (targetTime >= duration)
                    break;

                double followingSampleTime = nextSampleTime + outputInterval;
                if (followingSampleTime <= nextSampleTime)
                    throw new InvalidOperationException(
                        "The output interval is too small to advance the simulation time.");

                nextSampleTime = Math.Min(followingSampleTime, duration);
            }
        }

        return new SimulationResult<TState>(samples);
    }

    private sealed class ModelOde(
        IPhysicalModel<TSystem, TState, TDerivative> model)
        : IODE<TState, TDerivative>
    {
        public TState InitialState => model.InitialState;

        public double InitialVariable => 0d;

        public TDerivative Derivate(double variable, TState state) =>
            model.Derivative(
                Quantity<Time>.FromSI(variable, UnitsSI.Second),
                state);
    }
}