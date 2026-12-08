# Обичне диференцијалне једначине

Нејмспејс `BRSE.Numerics.DifferentialEquations` садржи интерфејсе за
представљање обичних диференцијалних једначина, простора стања и нумеричких
решавача и корачних метода.

## Једначина са истим типом стања и извода

Проблем почетних вредности представља систем:

```text
S'(t) = f(t, S)
S(t₀) = S₀
```

Када су стање и његов извод истог типа, користи се `IODE<TState>`. Овај
интерфејс наслеђује `IODE<TState, TState>`, па постојеће једначине могу да се
користе и преко општијег интерфејса.

```csharp
using BRSE.Numerics.DifferentialEquations;

public sealed class SquaredOde : IODE<double>
{
    public double InitialState => 1d;
    public double InitialVariable => 0d;

    public double Derivate(double variable, double state) => state * state;
}

ISolverMethod<double> solver = new RungeKutta<double>(delta: 0.001d);
double stateAtHalf = solver.Solve(new SquaredOde(), 0.5d);
```

`InitialVariable` и `InitialState` задају `t₀` и `S₀`, а `Derivate` враћа
`f(t, S)`.

## Различити типови стања и извода

За једначине код којих се тип стања разликује од типа извода користи се
`IODE<TState, TDerivative>`. На пример, стање може бити тип позиције, док је
његов извод скаларна брзина:

```csharp
public readonly record struct Position(double Value);

public sealed class PositionOde : IODE<Position, double>
{
    public Position InitialState => new(0d);
    public double InitialVariable => 0d;

    public double Derivate(double variable, Position state) => 1d;
}
```

`IStateSpace<TState, TDerivative>` дефинише како се извод примењује на стање и
како се комбинује више извода. За претходни пример:

```csharp
public sealed class PositionStateSpace : IStateSpace<Position, double>
{
    public Position AddScaled(Position state, double derivative, double scale) =>
        new(state.Value + derivative * scale);

    public double Combine(
        ReadOnlySpan<(double Derivative, double Weight)> terms)
    {
        double result = 0d;
        foreach (var (derivative, weight) in terms)
            result += derivative * weight;
        return result;
    }
}

var solver = new RungeKutta<Position, double>(delta: 0.01d);
Position result = solver.Solve(
    new PositionOde(),
    new PositionStateSpace(),
    variable: 1d);
```

Комбиновање извода враћа њихов пондерисани збир. На пример, RK4 комбинује
`k₁`, `k₂`, `k₃` и `k₄` са тежинама `1/6`, `1/3`, `1/3` и `1/6`.

Када су типови стања и извода исти и подржавају операторе `+` и
множење са `double`, могу се користити уграђени `OperatorStateSpace<T, T>`,
као и једнопараметарски решавачи `ForwardEulerMethod<T>`, `RK2<T>` и
`RungeKutta<T>`. Они задржавају постојећи API за `IODE<T>`.

## Корачне методе и произвољно почетно стање

`IStepper<TState, TDerivative>` излаже један корак интеграције:

```csharp
TState Step(
    IODE<TState, TDerivative> ode,
    IStateSpace<TState, TDerivative> stateSpace,
    double variable,
    TState state,
    double stepSize);
```

Ово омогућава наставак интеграције од произвољног стања и вредности
независне променљиве, без поновног рачунања од почетних услова:

```csharp
IStepper<Position, double> stepper =
    new RungeKutta<Position, double>(delta: 0.01d);

Position nextState = stepper.Step(
    ode,
    stateSpace,
    variable: 5d,
    state: currentState,
    stepSize: 0.01d);
```

Ојлерова метода израчунава један извод по кораку, `RK2` два, а RK4 четири.
Класе `ForwardEulerMethod<TState, TDerivative>`, `RK2<TState, TDerivative>` и
`RungeKutta<TState, TDerivative>` имплементирају и `IStepper` и
`ISolverMethod<TState, TDerivative>`. Њихов `Solve` интегрише од почетних
услова до задате вредности, користећи исти корачни метод.

Величина корака задаје се конструктору као позитивна, коначна вредност која
није нула. Решавачи аутоматски подешавају последњи корак како би стигли тачно
до циљне вредности и подржавају интеграцију уназад.

## Једначине вишег реда

Једначина реда `n` може се представити системом првог реда увођењем стања са
вредностима функције и њених извода. За једначину другог реда:

```text
y''(t) = f(t, y, y')
y(t₀) = y₀
y'(t₀) = v₀
```

стање и његов извод су:

```text
S = (y, y')
S' = (y', y'') = (y', f(t, y, y'))
```

На пример, хармонијски осцилатор `y'' = -y` може користити `Vector2` као
стање и извод:

```csharp
using BRSE.Core.Structures;

public sealed class OscillatorOde : IODE<Vector2>
{
    public Vector2 InitialState => new(1d, 0d);
    public double InitialVariable => 0d;

    public Vector2 Derivate(double variable, Vector2 state) =>
        new(state.Y, -state.X);
}

var solver = new RungeKutta<Vector2>(delta: 0.01d);
Vector2 stateAtOne = solver.Solve(new OscillatorOde(), 1d);
```

`Vector2`, `Vector3`, `Vector4` и `Vector` из `BRSE.Core.Structures` могу се
користити са једнопараметарским решавачима јер подржавају потребне операторе.
