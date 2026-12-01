# Обичне диференцијалне једначине

Нејмспејс имена `BRSE.Numerics.DifferentialEquations` тренутно интерфејс за обичне диференцијалне једначине, као и имплементиране методе (а и интерфејс за њих) за њихово решавање.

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
