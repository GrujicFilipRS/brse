using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public static class ComplexRoots
{
    public static Complex Root(Complex value, int n)
    {
        if (n <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The root degree must be a positive integer.");
        }

        if (value.IsZero)
        {
            return Complex.Zero;
        }

        double magnitude = ComplexArithmetic.StableMagnitude(value);
        double phase = Math.Atan2(value.Imaginary, value.Real);

        double rootMagnitude = Math.Pow(magnitude, 1.0 / n);
        double rootPhase = phase / n;

        return new Complex(rootMagnitude * Math.Cos(rootPhase), rootMagnitude * Math.Sin(rootPhase));
    }

    public static Complex[] Roots(Complex value, int n)
    {
        if (n <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "The root degree must be a positive integer.");
        }

        if (value.IsZero)
        {
            return new Complex[n];
        }

        double magnitude = ComplexArithmetic.StableMagnitude(value);
        double phase = Math.Atan2(value.Imaginary, value.Real);

        double rootMagnitude = Math.Pow(magnitude, 1.0 / n);
        Complex[] roots = new Complex[n];

        for (int k = 0; k < n; k++)
        {
            double rootPhase = (phase + 2 * Math.PI * k) / n;
            roots[k] = new Complex(rootMagnitude * Math.Cos(rootPhase), rootMagnitude * Math.Sin(rootPhase));
        }

        return roots;
    }
}