using BRSE.Core.Structures;
using BRSE.Numerics.ComplexNumerics;

namespace BRSE.Numerics.Tests.ComplexNumerics;

public class ComplexDifferentiationTests
{
    [Fact]
    public void Derivative_returns_derivative_of_complex_polynomial()
    {
        Complex[] coefficients =
        [
            new Complex(1d, 3d),
            new Complex(3d, -2d),
            new Complex(-1d, 4d)
        ];

        Complex result = ComplexDifferentiation.PolynomialDerivative(coefficients, new Complex(1d, 2d));

        Assert.Equal(-15d, result.Real, 12);
        Assert.Equal(2d, result.Imaginary, 12);
    }

    [Fact]
    public void PolynomialDerivative_returns_linear_coefficient_at_zero()
    {
        Complex[] coefficients =
        [
            new Complex(4d, 3d),
            new Complex(2d, -5d),
            new Complex(6d, 1d)
        ];

        Complex result = ComplexDifferentiation.PolynomialDerivative(coefficients, Complex.Zero);

        Assert.Equal(2d, result.Real, 12);
        Assert.Equal(-5d, result.Imaginary, 12);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void PolynomialDerivative_throws_when_fewer_than_two_coefficients_are_provided(int coefficientCount)
    {
        Assert.Throws<ArgumentException>(() =>
            ComplexDifferentiation.PolynomialDerivative(new Complex[coefficientCount], Complex.Zero));
    }

    [Fact]
    public void PolynomialDerivative_throws_when_coefficients_are_null()
    {
        Assert.Throws<ArgumentException>(() => ComplexDifferentiation.PolynomialDerivative(null!, Complex.Zero));
    }
}