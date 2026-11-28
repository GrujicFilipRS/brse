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

public static class ComplexPolynomialSolver
{
    private static Complex EvaluatePolynomial(Complex[] coefficients, Complex x)
    {
        Complex result = Complex.Zero;
        for (int i = coefficients.Length - 1; i >= 0; i--)
        {
            result = ComplexArithmetic.MultiplyScaled(result, x) + coefficients[i];
        }
        return result;
    }

    public static Complex[] Solve(params Complex[] coefficients)
    {
        if (coefficients == null || coefficients.Length == 0)
        {
            throw new ArgumentException("Coefficients cannot be null or empty.", nameof(coefficients));
        }

        int degree = coefficients.Length - 1;
        if (degree < 1)
        {
            throw new ArgumentException("The polynomial must have at least one non-zero coefficient.", nameof(coefficients));
        }

        // Normalize coefficients
        Complex leadingCoefficient = coefficients[degree];
        if (leadingCoefficient.IsZero)
        {
            throw new ArgumentException("The leading coefficient cannot be zero.", nameof(coefficients));
        }

        Complex[] normalizedCoefficients = new Complex[degree + 1];
        for (int i = 0; i <= degree; i++)
        {
            normalizedCoefficients[i] = ComplexArithmetic.Divide(coefficients[i], leadingCoefficient);
        }

        // Use Durand-Kerner method to find roots
        Complex[] roots = new Complex[degree];
        for (int i = 0; i < degree; i++)
        {
            double angle = 2 * Math.PI * i / degree;
            roots[i] = new Complex(Math.Cos(angle), Math.Sin(angle));
        }

        const int maxIterations = 1000;
        const double tolerance = 1e-12;

        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            bool converged = true;

            for (int i = 0; i < degree; i++)
            {
                Complex numerator = EvaluatePolynomial(normalizedCoefficients, roots[i]);
                Complex denominator = Complex.One;

                for (int j = 0; j < degree; j++)
                {
                    if (i != j)
                    {
                        denominator = ComplexArithmetic.MultiplyScaled(denominator, roots[i] - roots[j]);
                    }
                }

                if (!denominator.IsZero)
                {
                    Complex correction = ComplexArithmetic.Divide(numerator, denominator);
                    roots[i] = roots[i] - correction;

                    if (ComplexArithmetic.StableMagnitude(correction) > tolerance)
                    {
                        converged = false;
                    }
                }
            }

            if (converged)
            {
                break;
            }
        }

        return roots;
    }
}