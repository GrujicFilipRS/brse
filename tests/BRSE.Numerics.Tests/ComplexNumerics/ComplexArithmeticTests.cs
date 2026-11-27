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
}
