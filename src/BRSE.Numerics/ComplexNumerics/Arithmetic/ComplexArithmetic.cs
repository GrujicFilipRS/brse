/**
* Implementation of complex arithmetic memory-safe operations
*/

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

    public static Complex MultiplyScaled(Complex a, Complex b)
    {
        double scaleA = Math.Max(Math.Abs(a.Real), Math.Abs(a.Imaginary));
        double scaleB = Math.Max(Math.Abs(b.Real), Math.Abs(b.Imaginary));

        if (scaleA == 0.0 || scaleB == 0.0)
        {
            return new Complex(0.0, 0.0);
        }

        double aRealScaled = a.Real / scaleA;
        double aImagScaled = a.Imaginary / scaleA;
        double bRealScaled = b.Real / scaleB;
        double bImagScaled = b.Imaginary / scaleB;

        double realPart = (aRealScaled * bRealScaled - aImagScaled * bImagScaled) * scaleA * scaleB;
        double imagPart = (aRealScaled * bImagScaled + aImagScaled * bRealScaled) * scaleA * scaleB;

        return new Complex(realPart, imagPart);
    }

    public static double StableMagnitude(Complex value)
    {
        double realAbs = Math.Abs(value.Real);
        double imagAbs = Math.Abs(value.Imaginary);

        if (realAbs == 0.0 && imagAbs == 0.0)
        {
            return 0.0;
        }

        double scale = Math.Max(realAbs, imagAbs);
        double scaledReal = value.Real / scale;
        double scaledImag = value.Imaginary / scale;

        return scale * Math.Sqrt(scaledReal * scaledReal + scaledImag * scaledImag);
    }

    public static Complex Pow(Complex value, Complex exponent)
    {
        if (value.IsZero)
        {
            if (exponent.IsZero)
            {
                throw new ArgumentException("0^0 is undefined.");
            }
            return Complex.Zero;
        }

        double magnitude = StableMagnitude(value);
        double phase = Math.Atan2(value.Imaginary, value.Real);

        double logMagnitude = Math.Log(magnitude);
        double newMagnitude = Math.Exp(logMagnitude * exponent.Real - phase * exponent.Imaginary);
        double newPhase = phase * exponent.Real + logMagnitude * exponent.Imaginary;

        return new Complex(newMagnitude * Math.Cos(newPhase), newMagnitude * Math.Sin(newPhase));
    }
}