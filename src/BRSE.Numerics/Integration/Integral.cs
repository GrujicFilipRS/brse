namespace BRSE.Numerics.Integration;

public struct Integral
{
    public double UpperBound { get; }
    public double LowerBound { get; }

    public Func<double, double> Function { get; }

    public Integral(double lowerBound, double upperBound, Func<double, double> function)
    {
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Function = function;
    }
}