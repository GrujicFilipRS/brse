using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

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