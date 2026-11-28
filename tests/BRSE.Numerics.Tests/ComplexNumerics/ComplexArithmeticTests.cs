using BRSE.Core.Structures;
using BRSE.Numerics.ComplexNumerics;

namespace BRSE.Numerics.Tests.ComplexNumerics;

public class ComplexArithmeticTests
{
    [Theory]
    [InlineData(5d, 3d, 2d, 1d, 2.6d, 0.2d)]
    [InlineData(5d, 3d, 1d, 2d, 2.2d, -1.4d)]
    public void Divide_returns_expected_quotient_for_each_ratio_branch(
        double dividendReal,
        double dividendImaginary,
        double divisorReal,
        double divisorImaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexArithmetic.Divide(
            new Complex(dividendReal, dividendImaginary),
            new Complex(divisorReal, divisorImaginary));

        Assert.Equal(expectedReal, result.Real, 12);
        Assert.Equal(expectedImaginary, result.Imaginary, 12);
    }

    [Fact]
    public void Divide_avoids_overflow_for_large_operands_in_real_dominant_branch()
    {
        Complex result = ComplexArithmetic.Divide(
            new Complex(1e308, 1e308),
            new Complex(1e308, 5e307));

        Assert.Equal(1.2d, result.Real, 12);
        Assert.Equal(0.4d, result.Imaginary, 12);
    }

    [Fact]
    public void Divide_avoids_overflow_for_large_operands_in_imaginary_dominant_branch()
    {
        Complex result = ComplexArithmetic.Divide(
            new Complex(1e308, 1e308),
            new Complex(5e307, 1e308));

        Assert.Equal(1.2d, result.Real, 12);
        Assert.Equal(-0.4d, result.Imaginary, 12);
    }

    [Theory]
    [InlineData(1d, 2d, 3d, 4d, -5d, 10d)]
    [InlineData(2d, -3d, 4d, 5d, 23d, -2d)]
    [InlineData(0d, 0d, 3d, 4d, 0d, 0d)]
    public void MultiplyScaled_returns_expected_product(
        double aReal,
        double aImaginary,
        double bReal,
        double bImaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexArithmetic.MultiplyScaled(
            new Complex(aReal, aImaginary),
            new Complex(bReal, bImaginary));

        Assert.Equal(expectedReal, result.Real, 12);
        Assert.Equal(expectedImaginary, result.Imaginary, 12);
    }

    [Fact]
    public void MultiplyScaled_avoids_intermediate_overflow_for_large_operands()
    {
        Complex result = ComplexArithmetic.MultiplyScaled(
            new Complex(1e200, 1e200),
            new Complex(1e-200, -1e-200));

        Assert.Equal(2d, result.Real, 12);
        Assert.Equal(0d, result.Imaginary, 12);
    }

    [Theory]
    [InlineData(3d, 4d, 5d)]
    [InlineData(-3d, -4d, 5d)]
    [InlineData(3e307, 4e307, 5e307)]
    [InlineData(3e-300, 4e-300, 5e-300)]
    [InlineData(0d, 0d, 0d)]
    public void StableMagnitude_returns_expected_magnitude(
        double real,
        double imaginary,
        double expected)
    {
        double result = ComplexArithmetic.StableMagnitude(new Complex(real, imaginary));

        Assert.InRange(result, expected - Math.Abs(expected) * 1e-12, expected + Math.Abs(expected) * 1e-12);
    }

    [Theory]
    [InlineData(2d, 0d, 3d, 0d, 8d, 0d)]
    [InlineData(3d, 4d, 0.5d, 0d, 2d, 1d)]
    [InlineData(-1d, 0d, 0.5d, 0d, 0d, 1d)]
    public void Pow_returns_expected_principal_complex_power(
        double valueReal,
        double valueImaginary,
        double exponentReal,
        double exponentImaginary,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexArithmetic.Pow(
            new Complex(valueReal, valueImaginary),
            new Complex(exponentReal, exponentImaginary));

        Assert.Equal(expectedReal, result.Real, 12);
        Assert.Equal(expectedImaginary, result.Imaginary, 12);
    }

    [Fact]
    public void Pow_supports_complex_exponents()
    {
        Complex result = ComplexArithmetic.Pow(new Complex(2d, 0d), new Complex(1d, 1d));
        double expectedMagnitude = 2d;
        double expectedPhase = Math.Log(2d);

        double expectedReal = expectedMagnitude * Math.Cos(expectedPhase);
        double expectedImaginary = expectedMagnitude * Math.Sin(expectedPhase);
        Assert.InRange(result.Real, expectedReal * (1d - 1e-12), expectedReal * (1d + 1e-12));
        Assert.InRange(result.Imaginary, expectedImaginary * (1d - 1e-12), expectedImaginary * (1d + 1e-12));
    }

    [Fact]
    public void Pow_avoids_magnitude_overflow_for_large_values()
    {
        Complex result = ComplexArithmetic.Pow(new Complex(1e308, 1e308), new Complex(0.5d, 0d));
        double expectedMagnitude = Math.Sqrt(Math.Sqrt(2d) * 1e308);
        double expectedPhase = Math.PI / 8d;

        double expectedReal = expectedMagnitude * Math.Cos(expectedPhase);
        double expectedImaginary = expectedMagnitude * Math.Sin(expectedPhase);
        Assert.InRange(result.Real, expectedReal * (1d - 1e-12), expectedReal * (1d + 1e-12));
        Assert.InRange(result.Imaginary, expectedImaginary * (1d - 1e-12), expectedImaginary * (1d + 1e-12));
    }

    [Fact]
    public void Pow_returns_zero_for_zero_base_and_nonzero_exponent()
    {
        Complex result = ComplexArithmetic.Pow(Complex.Zero, new Complex(2d, 1d));

        Assert.Equal(0d, result.Real);
        Assert.Equal(0d, result.Imaginary);
    }

    [Fact]
    public void Pow_throws_for_zero_to_the_zero_power()
    {
        Assert.Throws<ArgumentException>(() => ComplexArithmetic.Pow(Complex.Zero, Complex.Zero));
    }
}
