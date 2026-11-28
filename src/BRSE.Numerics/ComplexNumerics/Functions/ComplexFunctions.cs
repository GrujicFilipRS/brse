using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public static class ComplexFunctions
{
    public static Complex Exp(Complex value)
    {
        double expReal = Math.Exp(value.Real);
        double cosImaginary = Math.Cos(value.Imaginary);
        double sinImaginary = Math.Sin(value.Imaginary);

        return new Complex(expReal * cosImaginary, expReal * sinImaginary);
    }

    public static Complex Log(Complex value)
    {
        double magnitude = ComplexArithmetic.StableMagnitude(value);
        double phase = Math.Atan2(value.Imaginary, value.Real);

        return new Complex(Math.Log(magnitude), phase);
    }

    public static Complex Log10(Complex value)
    {
        double magnitude = ComplexArithmetic.StableMagnitude(value);
        double phase = Math.Atan2(value.Imaginary, value.Real);
        double ln10 = Math.Log(10d);

        return new Complex(Math.Log10(magnitude), phase / ln10);
    }

    public static Complex Pow(Complex value, Complex exponent)
    {
        Complex logValue = Log(value);
        Complex exponentLogValue = ComplexArithmetic.MultiplyScaled(exponent, logValue);

        return Exp(exponentLogValue);
    }

    public static Complex Sqrt(Complex value)
    {
        if (value.IsZero)
        {
            return Complex.Zero;
        }

        double realAbs = Math.Abs(value.Real);
        double imaginaryAbs = Math.Abs(value.Imaginary);
        double scale = Math.Max(realAbs, imaginaryAbs);

        double realScaled = value.Real / scale;
        double imaginaryScaled = value.Imaginary / scale;
        double magnitudeScaled = Math.Sqrt(realScaled * realScaled + imaginaryScaled * imaginaryScaled);

        double realPart = Math.Sqrt((magnitudeScaled + realScaled) * 0.5d) * Math.Sqrt(scale);
        double imaginaryPart = Math.CopySign(
            Math.Sqrt((magnitudeScaled - realScaled) * 0.5d) * Math.Sqrt(scale),
            value.Imaginary);

        return new Complex(realPart, imaginaryPart);
    }

    public static Complex Sin(Complex value)
    {
        double sinReal = Math.Sin(value.Real);
        double cosReal = Math.Cos(value.Real);
        double sinhImaginary = Math.Sinh(value.Imaginary);
        double coshImaginary = Math.Cosh(value.Imaginary);

        return new Complex(sinReal * coshImaginary, cosReal * sinhImaginary);
    }

    public static Complex Cos(Complex value)
    {
        double cosReal = Math.Cos(value.Real);
        double sinReal = Math.Sin(value.Real);
        double sinhImaginary = Math.Sinh(value.Imaginary);
        double coshImaginary = Math.Cosh(value.Imaginary);

        return new Complex(cosReal * coshImaginary, -sinReal * sinhImaginary);
    }

    public static Complex Tan(Complex value)
    {
        Complex sinValue = Sin(value);
        Complex cosValue = Cos(value);
        return ComplexArithmetic.Divide(sinValue, cosValue);
    }

    public static Complex Sinh(Complex value)
    {
        double sinhReal = Math.Sinh(value.Real);
        double coshReal = Math.Cosh(value.Real);
        double sinImaginary = Math.Sin(value.Imaginary);
        double cosImaginary = Math.Cos(value.Imaginary);

        return new Complex(sinhReal * cosImaginary, coshReal * sinImaginary);
    }

    public static Complex Cosh(Complex value)
    {
        double coshReal = Math.Cosh(value.Real);
        double sinhReal = Math.Sinh(value.Real);
        double cosImaginary = Math.Cos(value.Imaginary);
        double sinImaginary = Math.Sin(value.Imaginary);

        return new Complex(coshReal * cosImaginary, sinhReal * sinImaginary);
    }
}