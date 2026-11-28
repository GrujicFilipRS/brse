using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public static class ComplexDifferentiation
{
    public static Complex PolynomialDerivative(Complex[] coefficients, Complex x)
    {
        if (coefficients == null || coefficients.Length < 2)
        {
            throw new ArgumentException("Coefficients must contain at least two elements.", nameof(coefficients));
        }

        Complex result = Complex.Zero;
        for (int i = 1; i < coefficients.Length; i++)
        {
            Complex power = i == 1
                ? Complex.One
                : ComplexArithmetic.Pow(x, new Complex(i - 1, 0));
            result += ComplexArithmetic.MultiplyScaled(coefficients[i], new Complex(i, 0)) * power;
        }
        return result;
    }

    public enum DifferentiationMethod
    {
        Forward,
        Backward,
        Central
    }

    public static Complex Derivative(
        Func<Complex, Complex> function,
        Complex point,
        double step = 1e-6,
        DifferentiationMethod method = DifferentiationMethod.Central
    )
    {
        Complex h = new (step, 0);

        return method switch
        {
            DifferentiationMethod.Forward =>
                (function(point + h) - function(point)) / step,

            DifferentiationMethod.Backward =>
                (function(point) - function(point - h)) / step,

            DifferentiationMethod.Central =>
                (function(point + h) - function(point - h)) / (2 * step),

            _ => throw new ArgumentOutOfRangeException(nameof(method))
        };
    }
}