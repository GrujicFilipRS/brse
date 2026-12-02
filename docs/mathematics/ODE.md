# Обичне диференцијалне једначине

Нејмспејс имена `BRSE.Numerics.DifferentialEquations` поседује интерфејс за обичне диференцијалне једначине, као и имплементиране методе (а и интерфејс за њих) за њихово решавање.

## Дефинисање обичне диференцијалне једначине

Проблем почетних вредности представља се интерфејсом `IODE<TState>`. Он
описује систем првог степена:

```text
S'(t) = f(t, S)
S(t₀) = S₀
```

Напомена: овде променљиве `S`, `t`, `f`... не претстављају специфичне јединичне вредности из стварног света, него се искључиво користе као симболи за обележавање зависних и независних променљиви.

Својству `InitialVariable` додељује се вредност `t₀`, својству `InitialState`
вредност `S₀`, а методом `Derivate` дефинишите функцију извода `f(t, S)`.
Следећа имплементација, на пример, представља једначину `y' = y²`, `y(0) = 1`:

```csharp
using BRSE.Numerics.DifferentialEquations;

public sealed class SquaredOde : IODE<double>
{
    public double InitialState => 1d;
    public double InitialVariable => 0d;

    public double Derivate(double variable, double state) => state * state;
}
```

Интерфејс `ISolverMethod<TState>` дефинише операцију решавача:
`Solve(ode, t)` враћа процењено стање за задату вредност независне променљиве.

## Дефинисање диференцијалних једначина вишег реда

Диференцијална једначина реда `n` преводи се у систем првог реда увођењем
стања које садржи функцију и њене изводе до реда `n - 1`.

За једначину другог реда:

```text
y''(t) = f(t, y, y')
y(t₀) = y₀
y'(t₀) = v₀
```

дефинишу се изводи компоненти стања:

```text
S = (y, y')
S' = (y', y'') = (y', f(t, y, y'))
```

На пример, за Хармонијски осцилатор `y'' = -y`, `y(0) = 1`, `y'(0) = 0`
може се користити `BRSE.Core.Structures.Vector2`. Његова компонента `X`
представља позицију `y`, а компонента `Y` представља брзину `y'`.
Vector2 се може користити за опис стања једначине другог реда:

```csharp
using BRSE.Core.Structures;
using BRSE.Numerics.DifferentialEquations;

public sealed class OscillatorOde : IODE<Vector2>
{
    public Vector2 InitialState => new(x: 1d, y: 0d);

    public double InitialVariable => 0d;

    public Vector2 Derivate(
        double variable,
        Vector2 state) =>
        new(
            x: state.Y,
            y: -state.X);
}
```

Метод `Derivate` враћа систем првог реда: компонента `X` је `y'`, а компонента
`Y` је `y''`.

Да би се `Vector2` могао користити са `ForwardEulerMethod<TState>`, тип мора да
имплементира generic интерфејсе за сабирање два стања и множење стања скаларом
типа `double`. Након што `Vector2` имплементира ове интерфејсе, решавач се може
користити на исти начин као и за ODE првог реда:

```csharp
ISolverMethod<Vector2> solver =
    new ForwardEulerMethod<Vector2>(delta: 0.01d);

Vector2 state = solver.Solve(new OscillatorOde(), 1d);
double position = state.X;
double velocity = state.Y;
```

За једначину трећег реда стање садржи три компоненте:

```text
S = (y, y', y'')
S' = (y', y'', y''')
```

Стога се `IODE<TState>` имплементира са типом стања са три компоненте, на пример
са `Position`, `Velocity` и `Acceleration`. Почетна вредност додељује почетну
позицију, брзину и убрзање, док `Derivate` враћа њихове изводе. Иста конвенција
важи за једначине реда четири и више: стање има онолико компоненти колико има
почетних услова, односно колико је ред диференцијалне једначине.

Тип стања мора да подржава операције које захтева одабрани решавач. За
`ForwardEulerMethod<TState>` то су сабирање стања и множење стања скаларом типа
`double`, преко интерфејса `IAdditionOperators<TState, TState, TState>` и
`IMultiplyOperators<TState, double, TState>`.

## Пример решавања - експлицитна Ојлерова метода

`ForwardEulerMethod<TState>` израчунава наредно стање применом експлицитне
Ојлерове формуле:

```text
yₙ₊₁ = yₙ + h f(tₙ, yₙ)
tₙ₊₁ = tₙ + h
```

Тип стања мора да подржава сабирање два стања и множење стања скаларом типа
`double`, преко интерфејса
`IAdditionOperators<TState, TState, TState>` и
`IMultiplyOperators<TState, double, TState>`

Величина корака `h` задаје се приликом позива конструктора. Подразумевана
вредност је `0.01` (имплементација ће у будућности променити):

```csharp
IODE<double> ode = new SquaredOde();
ISolverMethod<double> solver = new ForwardEulerMethod<double>(delta: 0.0001d);

double stateAtHalf = solver.Solve(ode, 0.5d);
```

Тачна вредност за овај пример при `t = 0.5` износи `2`, док решавач враћа
нумеричку апроксимацију. Мањи кораци углавном побољшавају апроксимацију овом
методом, али захтевају више итерација.
