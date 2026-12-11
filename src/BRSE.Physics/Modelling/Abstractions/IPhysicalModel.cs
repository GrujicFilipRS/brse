using BRSE.Physics.Units;

namespace BRSE.Physics.Modelling;

public interface IPhysicalModel<TSystem, TState, TDerivative>
{
    TSystem System { get; }

    TState InitialState { get; }

    TDerivative Derivative(
        Quantity<Time> time,
        TState state);
}