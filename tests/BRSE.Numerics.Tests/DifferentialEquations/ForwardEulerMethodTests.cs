using BRSE.Numerics.DifferentialEquations;
using System.Numerics;

using BRSEVector2 = BRSE.Core.Structures.Vector2;
using BRSEVector3 = BRSE.Core.Structures.Vector3;
using BRSEVector4 = BRSE.Core.Structures.Vector4;
using BRSEVector = BRSE.Core.Structures.Vector;

namespace BRSE.Numerics.Tests.DifferentialEquations;

public class ForwardEulerMethodTests
{
    [Fact]
    public void Solve_approximates_solution_for_square_ode()
    {
        TestOde ode = new(1d, 0d, (_, state) => state * state);
        ForwardEulerMethod<double> solver = new(delta: 0.0001d);

        Assert.Equal(1d, ode.InitialState);
        Assert.Equal(0d, ode.InitialVariable);
        Assert.Equal(1d, ode.Derivate(ode.InitialVariable, ode.InitialState));
        Assert.Equal(2d, solver.Solve(ode, 0.5d), 3);
    }

    [Fact]
    public void Solve_uses_current_variable_and_updated_state_for_each_step()
    {
        TestOde ode = new(1d, 2d, (variable, state) => variable + state);
        ForwardEulerMethod<double> solver = new(delta: 0.25d);

        Assert.Equal(2.75d, solver.Solve(ode, 2.5d));
    }

    [Fact]
    public void Solve_integrates_backwards_using_negative_steps()
    {
        TestOde ode = new(0d, 1d, (variable, _) => variable);
        ForwardEulerMethod<double> solver = new(delta: 0.25d);

        Assert.Equal(-0.4875d, solver.Solve(ode, 0.4d), 12);
    }

    [Fact]
    public void Solve_returns_initial_state_without_derivative_calls_when_target_equals_initial_variable()
    {
        int derivativeCalls = 0;
        TestOde ode = new(1d, 1d, (_, _) =>
        {
            derivativeCalls++;
            return 1d;
        });
        ForwardEulerMethod<double> solver = new();

        Assert.Equal(1d, solver.Solve(ode, 1d));
        Assert.Equal(0, derivativeCalls);
    }

    [Fact]
    public void Solve_uses_default_step_size()
    {
        TestOde ode = new(0d, 0d, (_, _) => 1d);
        ForwardEulerMethod<double> solver = new();

        Assert.Equal(0.01d, solver.Solve(ode, 0.01d), 12);
    }

    [Fact]
    public void Solve_models_second_order_ivp_as_coupled_first_order_system()
    {
        SecondOrderOde ode = new(
            initialPosition: 1d,
            initialVelocity: 0d);
        ForwardEulerMethod<TwoComponentState> solver = new(delta: 0.1d);

        TwoComponentState state = solver.Solve(ode, 0.3d);

        Assert.Equal(0.97d, state.First, 12);
        Assert.Equal(-0.299d, state.Second, 12);
    }

    [Fact]
    public void Solve_models_third_order_ivp_as_coupled_first_order_system()
    {
        ThirdOrderOde ode = new(
            initialPosition: 0d,
            initialVelocity: 0d,
            initialAcceleration: 0d);
        ForwardEulerMethod<ThreeComponentState> solver = new(delta: 0.25d);

        ThreeComponentState state = solver.Solve(ode, 0.75d);

        Assert.Equal(0.015625d, state.Position, 12);
        Assert.Equal(0.1875d, state.Velocity, 12);
        Assert.Equal(0.75d, state.Acceleration, 12);
    }

    [Fact]
    public void Solve_models_second_order_ivp_with_vector2_state()
    {
        Vector2Ode ode = new(
            initialPosition: 1d,
            initialVelocity: 0d);
        ForwardEulerMethod<BRSEVector2> solver = new(delta: 0.1d);

        BRSEVector2 state = solver.Solve(ode, 0.3d);

        Assert.Equal(0.97d, state.X, 12);
        Assert.Equal(-0.299d, state.Y, 12);
    }

    [Fact]
    public void Solve_models_third_order_ivp_with_vector3_state()
    {
        Vector3Ode ode = new(
            initialPosition: 0d,
            initialVelocity: 0d,
            initialAcceleration: 0d);
        ForwardEulerMethod<BRSEVector3> solver = new(delta: 0.25d);

        BRSEVector3 state = solver.Solve(ode, 0.75d);

        Assert.Equal(0.015625d, state.X, 12);
        Assert.Equal(0.1875d, state.Y, 12);
        Assert.Equal(0.75d, state.Z, 12);
    }

    [Fact]
    public void Solve_models_fourth_order_ivp_with_vector4_state()
    {
        Vector4Ode ode = new();
        ForwardEulerMethod<BRSEVector4> solver = new(delta: 0.25d);

        BRSEVector4 state = solver.Solve(ode, 1d);

        Assert.Equal(0.00390625d, state.X, 12);
        Assert.Equal(0.0625d, state.Y, 12);
        Assert.Equal(0.375d, state.Z, 12);
        Assert.Equal(1d, state.W, 12);
    }

    [Fact]
    public void Solve_models_dynamic_order_ivp_with_vector_state()
    {
        DynamicVectorOde ode = new();
        ForwardEulerMethod<BRSEVector> solver = new(delta: 0.25d);

        BRSEVector state = solver.Solve(ode, 0.75d);

        Assert.Equal(4, state.N);
        Assert.Equal(0d, state.Values[0], 12);
        Assert.Equal(0.015625d, state.Values[1], 12);
        Assert.Equal(0.1875d, state.Values[2], 12);
        Assert.Equal(0.75d, state.Values[3], 12);
    }

    private sealed class TestOde(
        double initialState,
        double initialVariable,
        Func<double, double, double> derivative) : IODE<double>
    {
        public double InitialState { get; } = initialState;
        public double InitialVariable { get; } = initialVariable;

        public double Derivate(double variable, double state) => derivative(variable, state);
    }

    private sealed class SecondOrderOde(
        double initialPosition,
        double initialVelocity) : IODE<TwoComponentState>
    {
        public TwoComponentState InitialState { get; } =
            new(initialPosition, initialVelocity);
        public double InitialVariable => 0d;

        public TwoComponentState Derivate(
            double variable,
            TwoComponentState state) =>
            new(state.Second, -state.First);
    }

    private sealed class ThirdOrderOde(
        double initialPosition,
        double initialVelocity,
        double initialAcceleration) : IODE<ThreeComponentState>
    {
        public ThreeComponentState InitialState { get; } =
            new(initialPosition, initialVelocity, initialAcceleration);
        public double InitialVariable => 0d;

        public ThreeComponentState Derivate(
            double variable,
            ThreeComponentState state) =>
            new(state.Velocity, state.Acceleration, 1d);
    }

    private sealed class Vector2Ode(
        double initialPosition,
        double initialVelocity) : IODE<BRSE.Core.Structures.Vector2>
    {
        public BRSE.Core.Structures.Vector2 InitialState { get; } =
            new(initialPosition, initialVelocity);
        public double InitialVariable => 0d;

        public BRSE.Core.Structures.Vector2 Derivate(double variable, BRSE.Core.Structures.Vector2 state) =>
            new(state.Y, -state.X);
    }

    private sealed class Vector3Ode(
        double initialPosition,
        double initialVelocity,
        double initialAcceleration) : IODE<BRSEVector3>
    {
        public BRSEVector3 InitialState { get; } =
            new(initialPosition, initialVelocity, initialAcceleration);
        public double InitialVariable => 0d;

        public BRSEVector3 Derivate(double variable, BRSEVector3 state) =>
            new(state.Y, state.Z, 1d);
    }

    private sealed class Vector4Ode : IODE<BRSEVector4>
    {
        public BRSEVector4 InitialState { get; } = new(0d, 0d, 0d, 0d);
        public double InitialVariable => 0d;

        public BRSEVector4 Derivate(double variable, BRSEVector4 state) =>
            new(state.Y, state.Z, state.W, 1d);
    }

    private sealed class DynamicVectorOde : IODE<BRSEVector>
    {
        public BRSEVector InitialState { get; } =
            new([0d, 0d, 0d, 0d]);
        public double InitialVariable => 0d;

        public BRSEVector Derivate(double variable, BRSEVector state) =>
            new([state.Values[1], state.Values[2], state.Values[3], 1d]);
    }

    private readonly record struct TwoComponentState(
        double First,
        double Second) :
        IAdditionOperators<TwoComponentState, TwoComponentState, TwoComponentState>,
        IMultiplyOperators<TwoComponentState, double, TwoComponentState>
    {
        public static TwoComponentState operator +(
            TwoComponentState left,
            TwoComponentState right) =>
            new(left.First + right.First, left.Second + right.Second);

        public static TwoComponentState operator *(
            TwoComponentState state,
            double scalar) =>
            new(state.First * scalar, state.Second * scalar);
    }

    private readonly record struct ThreeComponentState(
        double Position,
        double Velocity,
        double Acceleration) :
        IAdditionOperators<ThreeComponentState, ThreeComponentState, ThreeComponentState>,
        IMultiplyOperators<ThreeComponentState, double, ThreeComponentState>
    {
        public static ThreeComponentState operator +(
            ThreeComponentState left,
            ThreeComponentState right) =>
            new(
                left.Position + right.Position,
                left.Velocity + right.Velocity,
                left.Acceleration + right.Acceleration);

        public static ThreeComponentState operator *(
            ThreeComponentState state,
            double scalar) =>
            new(
                state.Position * scalar,
                state.Velocity * scalar,
                state.Acceleration * scalar);
    }
}
