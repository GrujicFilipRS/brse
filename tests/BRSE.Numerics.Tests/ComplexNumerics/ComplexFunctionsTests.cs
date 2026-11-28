using BRSE.Core.Structures;
using BRSE.Numerics.ComplexNumerics;

namespace BRSE.Numerics.Tests.ComplexNumerics;

public class ComplexFunctionsTests
{
    [Theory]
    [InlineData(0d, 0d, 1d, 0d)]
    [InlineData(1d, 0d, 2.718281828459045d, 0d)]
    [InlineData(0d, 3.141592653589793d, -1d, 0d)]
    [InlineData(0d, 1.5707963267948966d, 0d, 1d)]
    public void Exp_returns_expected_complex_exponential(
        double real,
        double imaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexFunctions.Exp(new Complex(real, imaginary));

        AssertComplexEqual(expectedReal, expectedImaginary, result, 12);
    }

    [Theory]
    [InlineData(3d, 4d, 1.6094379124341003d, 0.9272952180016122d)]
    [InlineData(-1d, 0d, 0d, 3.141592653589793d)]
    [InlineData(1d, 0d, 0d, 0d)]
    [InlineData(0d, 1d, 0d, 1.5707963267948966d)]
    public void Log_returns_expected_complex_logarithm(
        double real,
        double imaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexFunctions.Log(new Complex(real, imaginary));

        AssertComplexEqual(expectedReal, expectedImaginary, result, 12);
    }

    [Fact]
    public void Log_avoids_magnitude_overflow()
    {
        Complex result = ComplexFunctions.Log(new Complex(1e308, 1e308));

        AssertComplexEqual(Math.Log(1e308) + Math.Log(Math.Sqrt(2d)), Math.PI / 4d, result, 12);
    }

    [Fact]
    public void Log10_returns_expected_complex_logarithm()
    {
        Complex result = ComplexFunctions.Log10(new Complex(100d, 0d));

        AssertComplexEqual(2d, 0d, result, 12);
    }

    [Fact]
    public void Log10_scales_the_phase_by_natural_log_of_ten()
    {
        Complex result = ComplexFunctions.Log10(new Complex(1d, 1d));

        AssertComplexEqual(Math.Log10(Math.Sqrt(2d)), Math.PI / 4d / Math.Log(10d), result, 12);
    }

    [Theory]
    [InlineData(2d, 0d, 3d, 0d, 8d, 0d)]
    [InlineData(-1d, 0d, 0.5d, 0d, 0d, 1d)]
    [InlineData(3d, 4d, 0.5d, 0d, 2d, 1d)]
    public void Pow_returns_expected_complex_power(
        double valueReal,
        double valueImaginary,
        double exponentReal,
        double exponentImaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexFunctions.Pow(
            new Complex(valueReal, valueImaginary),
            new Complex(exponentReal, exponentImaginary));

        AssertComplexEqual(expectedReal, expectedImaginary, result, 12);
    }

    [Theory]
    [InlineData(9d, 0d, 3d, 0d)]
    [InlineData(-4d, 0d, 0d, 2d)]
    [InlineData(3d, 4d, 2d, 1d)]
    public void Sqrt_returns_expected_complex_square_root(
        double real,
        double imaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexFunctions.Sqrt(new Complex(real, imaginary));

        AssertComplexEqual(expectedReal, expectedImaginary, result, 12);
    }

    [Fact]
    public void Sin_matches_identity_for_pure_imaginary_value()
    {
        Complex result = ComplexFunctions.Sin(new Complex(0d, 1d));

        AssertComplexEqual(0d, Math.Sinh(1d), result, 12);
    }

    [Fact]
    public void Cos_matches_identity_for_pure_imaginary_value()
    {
        Complex result = ComplexFunctions.Cos(new Complex(0d, 1d));

        AssertComplexEqual(Math.Cosh(1d), 0d, result, 12);
    }

    [Fact]
    public void Tan_matches_formula_for_pure_imaginary_value()
    {
        Complex result = ComplexFunctions.Tan(new Complex(0d, 1d));

        AssertComplexEqual(0d, Math.Tanh(1d), result, 12);
    }

    [Fact]
    public void Sinh_matches_identity_for_pure_real_value()
    {
        Complex result = ComplexFunctions.Sinh(new Complex(1d, 0d));

        AssertComplexEqual(Math.Sinh(1d), 0d, result, 12);
    }

    [Fact]
    public void Cosh_matches_identity_for_pure_real_value()
    {
        Complex result = ComplexFunctions.Cosh(new Complex(1d, 0d));

        AssertComplexEqual(Math.Cosh(1d), 0d, result, 12);
    }

    [Theory]
    [InlineData(0d, 0d)]
    [InlineData(1d, 2d)]
    [InlineData(-3d, 0.5d)]
    public void Hyperbolic_functions_satisfy_cosh_squared_minus_sinh_squared(
        double real,
        double imaginary)
    {
        Complex value = new(real, imaginary);
        Complex sinh = ComplexFunctions.Sinh(value);
        Complex cosh = ComplexFunctions.Cosh(value);

        double realIdentity =
            cosh.Real * cosh.Real - cosh.Imaginary * cosh.Imaginary -
            sinh.Real * sinh.Real + sinh.Imaginary * sinh.Imaginary;
        double imaginaryIdentity =
            2d * cosh.Real * cosh.Imaginary -
            2d * sinh.Real * sinh.Imaginary;

        AssertComplexEqual(1d, 0d, new Complex(realIdentity, imaginaryIdentity), 12);
    }

    [Fact]
    public void Trigonometric_functions_satisfy_sin_squared_plus_cos_squared()
    {
        Complex value = new(1d, 2d);
        Complex sin = ComplexFunctions.Sin(value);
        Complex cos = ComplexFunctions.Cos(value);

        double realIdentity =
            sin.Real * sin.Real - sin.Imaginary * sin.Imaginary +
            cos.Real * cos.Real - cos.Imaginary * cos.Imaginary;
        double imaginaryIdentity =
            2d * sin.Real * sin.Imaginary +
            2d * cos.Real * cos.Imaginary;

        AssertComplexEqual(1d, 0d, new Complex(realIdentity, imaginaryIdentity), 12);
    }

    private static void AssertComplexEqual(
        double expectedReal,
        double expectedImaginary,
        Complex actual,
        int decimalPlaces)
    {
        Assert.Equal(expectedReal, actual.Real, decimalPlaces);
        Assert.Equal(expectedImaginary, actual.Imaginary, decimalPlaces);
    }
}