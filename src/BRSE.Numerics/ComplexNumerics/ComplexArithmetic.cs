using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public static class ComplexArithmetic
{
    public static Complex Divide(Complex dividend, Complex divisor)
    {
        double a = dividend.Real;
        double b = dividend.Imaginary;
        double c = divisor.Real;
        double d = divisor.Imaginary;

        double r, t, realPart, imagPart;

        if (Math.Abs(d) <= Math.Abs(c))
        {
            r = d / c;
            t = c + d * r;
            if (r != 0.0)
            {
                realPart = (a + b * r) / t;
                imagPart = (b - a * r) / t;
            }
            else
            {
                realPart = (a + d * (b / c)) / t;
                imagPart = (b - d * (a / c)) / t;
            }
        }
        else
        {
            r = c / d;
            t = c * r + d;
            if (r != 0.0)
            {
                realPart = (a * r + b) / t;
                imagPart = (b * r - a) / t;
            }
            else
            {
                realPart = (c * (a / d) + b) / t;
                imagPart = (c * (b / d) - a) / t;
            }
        }

        return new Complex(realPart, imagPart);
    }

    // public static Complex MultiplyScaled(
    //     Complex a,
    //     Complex b);

    // public static double StableMagnitude(Complex value);
}