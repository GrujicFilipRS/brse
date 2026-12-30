# Физички системи и симулације

Модел физичког система описује његово почетно стање и начин на који се стање
мења током времена. `Simulation.Run()` нумерички интегрише тај модел и враћа
временске узорке стања.

Модели, стања, силе и окружења припадају простору имена `BRSE.Physics.Modelling`
(пројекат `BRSE.Physics`). Типови `Simulation`, `SimulationSettings`,
`SimulationResult` и `SimulationSample` налазе се у простору имена и пројекту
`BRSE.Simulation`, који зависи од `BRSE.Physics` и `BRSE.Numerics`.

## Основни типови

- `IPhysicalSystem` је општа ознака за физички систем. Не захтева масу или
  било које друго специфично физичко својство.
- `IHasMass : IPhysicalSystem` се користи само за системе чија маса је
  релевантна за модел или силу.
- Интерфејси система описују стабилна својства система која обично нису део
  стања које се интегрише. Такви примери су `IHasMass`, `IHasVolume` и
  `IHasMomentOfInertia`.
- Положај, брзина, убрзање и други променљиви физички статусни елементи припадају
  типу стања, а не интерфејсу система. На пример, брзина лопте може да се мења
  током времена и требало би да буде члан `IPhysicalState` стања модела.
- Интерфејси система налазе се у фасцикли `Modelling/Systems`, а интерфејси
  окружења у `Modelling/Environments`. Типови у фасциклици
  `Modelling/Abstractions` описују опште моделе, стања и силе.
- `IPhysicalEnvironment` је општа ознака за окружење. Својствени
  интерфејси окружења налазе се у фасцикли `Modelling/Environments`.
- `IHasGravitationalField` описује окружење са гравитационим пољем,
  `IHasPressure` притисак, `IHasTemperature` температуру и `IHasDensity`
  густину. Посебан интерфејс `IGravitationalEnvironment` комбинује
  општу ознаку окружења са гравитационим својством ради једноставније употребе.
- `IPhysicalState` је ознака за тип који представља стање система. Стање може
  да буде структура, запис или сложенији тип.
- `IPhysicalModel<TSystem, TState, TDerivative>` даје систем, почетно стање и
  функцију `Derivative(time, state)`. Функција враћа извод стања у датом
  тренутку.
- `IStateSpace<TState, TDerivative>` дефинише како се извод примењује на
  стање (`AddScaled`) и како се комбинује више извода (`Combine`). Пошто
  симулација не претпоставља да стање подржава аритметичке операторе, овај
  простор стања је обавезан аргумент конструктора.

## Пример: равномерно спуштање

У следећем примеру висина тела се смањује брзином од 2 m/s. Вредности извода
су изражене у SI јединицама.

```csharp
using BRSE.Numerics.DifferentialEquations;
using BRSE.Physics.Modelling;
using BRSE.Physics.Units;
using BRSE.Simulation;

public sealed class Body : IHasMass
{
    public Quantity<Mass> Mass { get; } = new(1d, UnitsSI.Kilogram);
}

public readonly record struct AltitudeState(Quantity<Length> Height)
    : IPhysicalState;

public sealed class DescentModel
    : IPhysicalModel<Body, AltitudeState, double>
{
    public Body System { get; } = new();

    public AltitudeState InitialState =>
        new(new Quantity<Length>(100d, UnitsSI.Meter));

    // Извод висине је брзина, у метрима у секунди.
    public double Derivative(Quantity<Time> time, AltitudeState state) => -2d;
}

public sealed class AltitudeStateSpace : IStateSpace<AltitudeState, double>
{
    public AltitudeState AddScaled(
        AltitudeState state,
        double derivative,
        double scale) =>
        new(Quantity<Length>.FromSI(
            state.Height.SIValue + derivative * scale,
            UnitsSI.Meter));

    public double Combine(ReadOnlySpan<(double Derivative, double Weight)> terms)
    {
        double result = 0d;
        foreach (var (derivative, weight) in terms)
            result += derivative * weight;
        return result;
    }
}
```

Затим се задају трајање симулације, највећи корак интеграције и размак између
излазних узорака:

```csharp
SimulationSettings settings = new(
    duration: new Quantity<Time>(10d, UnitsSI.Second),
    stepSize: new Quantity<Time>(0.02d, UnitsSI.Second),
    outputInterval: new Quantity<Time>(1d, UnitsSI.Second));

Simulation<Body, AltitudeState, double> simulation = new(
    new DescentModel(),
    settings,
    new AltitudeStateSpace());

SimulationResult<AltitudeState> result = simulation.Run();

foreach (SimulationSample<AltitudeState> sample in result.Samples)
{
    Console.WriteLine(
        $"t = {sample.Time.Value} s, h = {sample.State.Height.Value} m");
}
```

Пошто је `IncludeInitialState` подразумевано `true`, резултат садржи узорак у
тренутку нула. У овом примеру се узорци затим добијају сваке секунде, а
последњи узорак је у тренутку 10 s. Његова висина је приближно 80 m.
Коначни и почетни узорак доступни су преко `FinalSample` и `InitialSample`,
а сви узорци преко `Samples`.

## Подешавање интеграције

Симулација подразумевано користи RK4 (`RungeKutta<TState, TDerivative>`).
Други корачник може да се проследи као последњи аргумент конструктора, на
пример:

```csharp
Simulation<Body, AltitudeState, double> simulation = new(
    new DescentModel(),
    settings,
    new AltitudeStateSpace(),
    new ForwardEulerMethod<AltitudeState, double>());
```

`Duration`, `StepSize` и `OutputInterval` морају бити коначне, позитивне
величине времена. Ако се `OutputInterval` изостави, користи се `StepSize`.
Симулација по потреби скраћује корак да би стигла тачно до излазног времена и
краја трајања; зато последњи корак до узорка може бити краћи од `StepSize`.
Завршно стање се увек додаје у резултат, чак и када се не поклапа са редовним
излазним интервалом. Почетни узорак може да се искључи овако:

```csharp
SimulationSettings settingsWithoutInitialSample = new(
    duration: new Quantity<Time>(10d, UnitsSI.Second),
    stepSize: new Quantity<Time>(0.02d, UnitsSI.Second))
{
    IncludeInitialState = false
};
```

Време које се прослеђује методи модела и времена узорака заснована су на SI
секундама, без обзира на јединицу коришћену при креирању подешавања.

## Коришћење сила у моделу

`Simulation.Run()` позива `IPhysicalModel.Derivative` током интеграције. Он
не позива аутоматски имплементације `IForce<TSystem, TState>`. Ако модел
користи силу, његова метода `Derivative` треба да позове одговарајућу силу
(на пример `UniformGravitationalForce<TSystem, TState>`), сабере релевантне
утицаје и израчуна извод стања, као што је убрзање из резултујуће силе и масе.
Системи који немају масу могу директно да имплементирају `IPhysicalSystem`
без икаквих додатних захтева. Масу захтевају само капабилити интерфејси попут
`IHasMass`, а гравитационо поље се моделује помоћу
`IGravitationalEnvironment` тако да се уопштено окружење не оптерећује тим
појмом. Систем може истовремено да комбинује стабилна системска својства,
на пример `IHasMass` и `IHasMomentOfInertia`. Положај и брзина се не изражавају
кроз овакве интерфејсе јер се обично налазе у стању.

## Кретање материјалне тачке

`PointMassModel<TSystem>` је готов модел транслаторног кретања тела са масом.
Он сам позива све прослеђене силе, сабира их и рачуна убрзање `a = ΣF / m`.
Стање `PointMassState` садржи положај и брзину, а `PointMassStateSpace` је
одговарајући простор стања. Ротација тела није обухваћена.

У примеру је `Ball` систем који имплементира `IHasMass`, а `UniformGravity`
окружење које имплементира `IGravitationalEnvironment`. Поред простора имена
из првог примера потребни су и `BRSE.Physics.Mechanics` и
`BRSE.Physics.Structures`.

```csharp
PointMassState initialState = new(
    new Vector3<Length>(
        new(0d, UnitsSI.Meter),
        new(0d, UnitsSI.Meter),
        new(0d, UnitsSI.Meter)),
    new Vector3<Velocity>(
        new(30d, UnitsSI.MetersPerSecond),
        new(0d, UnitsSI.MetersPerSecond),
        new(40d, UnitsSI.MetersPerSecond)));

PointMassModel<Ball> model = new(
    new Ball(),
    initialState,
    new UniformGravity(),
    [new UniformGravitationalForce<Ball, PointMassState>()]);

Simulation<Ball, PointMassState, PointMassDerivative> simulation = new(
    model,
    settings,
    new PointMassStateSpace());
```
