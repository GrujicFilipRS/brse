using BRSE.Core.Structures;
using BRSE.Numerics.ComplexNumerics;

namespace BRSE.Numerics.Tests.ComplexNumerics;

public class ComplexRootsTests
{
    [Theory]
    [InlineData(9d, 0d, 2, 3d, 0d)]
    [InlineData(-4d, 0d, 2, 0d, 2d)]
    [InlineData(0d, 8d, 3, 1.7320508075688772d, 1d)]
    [InlineData(3d, 4d, 2, 2d, 1d)]
    [InlineData(0d, 0d, 5, 0d, 0d)]
    public void Root_returns_principal_root(
        double real,
        double imaginary,
        int degree,
        double expectedReal,
        double expectedImaginary)
    {
        Complex result = ComplexRoots.Root(new Complex(real, imaginary), degree);

        AssertComplexEqual(expectedReal, expectedImaginary, result, 12);
    }

    [Fact]
    public void Root_rejects_non_positive_degree()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ComplexRoots.Root(Complex.One, 0));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ComplexRoots.Root(Complex.One, -2));
    }

    [Theory]
    [InlineData(1d, 0d, 1)]
    [InlineData(1d, 0d, 2)]
    [InlineData(1d, 0d, 4)]
    [InlineData(-8d, 0d, 3)]
    [InlineData(3d, 4d, 3)]
    public void Roots_returns_all_distinct_nth_roots(
        double real,
        double imaginary,
        int degree)
    {
        Complex value = new(real, imaginary);
        Complex[] roots = ComplexRoots.Roots(value, degree);

        Assert.Equal(degree, roots.Length);

        for (int i = 0; i < roots.Length; i++)
        {
            Assert.False(double.IsNaN(roots[i].Real));
            Assert.False(double.IsNaN(roots[i].Imaginary));

            Complex raised = Raise(roots[i], degree);
            AssertComplexEqual(value.Real, value.Imaginary, raised, 9);
        }
    }

    [Fact]
    public void Roots_returns_zero_repeated_degree_times()
    {
        Complex[] roots = ComplexRoots.Roots(Complex.Zero, 4);

        Assert.Equal(4, roots.Length);
        Assert.All(roots, root => AssertComplexEqual(0d, 0d, root, 12));
    }

    [Fact]
    public void Roots_rejects_non_positive_degree()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ComplexRoots.Roots(Complex.One, 0));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ComplexRoots.Roots(Complex.One, -1));
    }

    [Fact]
    public void Solve_returns_linear_polynomial_root()
    {
        Complex[] roots = ComplexPolynomialSolver.Solve(
            new Complex(-2d, 0d),
            Complex.One);

        Assert.Single(roots);
        AssertComplexEqual(2d, 0d, roots[0], 9);
    }

    [Theory]
    [InlineData(6d, -5d, 1d, 2d, 3d)]
    [InlineData(4d, -4d, 1d, 2d, 2d)]
    public void Solve_returns_quadratic_roots(
        double constant,
        double linear,
        double quadratic,
        double expectedFirstReal,
        double expectedSecondReal)
    {
        Complex[] roots = ComplexPolynomialSolver.Solve(
            new Complex(constant, 0d),
            new Complex(linear, 0d),
            new Complex(quadratic, 0d));

        Assert.Equal(2, roots.Length);
        AssertRootSet(
            [
                new Complex(expectedFirstReal, 0d),
                new Complex(expectedSecondReal, 0d)
            ],
            roots);
    }

    [Fact]
    public void Solve_returns_complex_quadratic_roots()
    {
        Complex[] roots = ComplexPolynomialSolver.Solve(
            Complex.One,
            Complex.Zero,
            Complex.One);

        Assert.Equal(2, roots.Length);
        AssertRootSet(
            [
                new Complex(0d, 1d),
                new Complex(0d, -1d)
            ],
            roots);
    }

    [Fact]
    public void Solve_returns_cubic_roots()
    {
        Complex[] roots = ComplexPolynomialSolver.Solve(
            new Complex(-8d, 0d),
            Complex.Zero,
            Complex.Zero,
            Complex.One);

        Assert.Equal(3, roots.Length);
        AssertRootSet(
            [
                new Complex(2d, 0d),
                new Complex(-1d, Math.Sqrt(3d)),
                new Complex(-1d, -Math.Sqrt(3d))
            ],
            roots);
    }

    [Fact]
    public void Solve_rejects_missing_coefficients()
    {
        Assert.Throws<ArgumentException>(() => ComplexPolynomialSolver.Solve());
    }

    [Fact]
    public void Solve_rejects_constant_polynomial()
    {
        Assert.Throws<ArgumentException>(() => ComplexPolynomialSolver.Solve(Complex.One));
    }

    [Fact]
    public void Solve_rejects_zero_leading_coefficient()
    {
        Assert.Throws<ArgumentException>(() => ComplexPolynomialSolver.Solve(
            new Complex(1d, 0d),
            Complex.Zero));
    }

    [Fact]
    public void Solve_handles_complex_coefficients()
    {
        Complex[] roots = ComplexPolynomialSolver.Solve(
            new Complex(-1d, 0d),
            new Complex(1d, 1d),
            Complex.One);

        Assert.Equal(2, roots.Length);
        foreach (Complex root in roots)
        {
            Assert.True(IsPolynomialZero(root,
                new Complex(-1d, 0d),
                new Complex(1d, 1d),
                Complex.One));
        }
    }

    [Theory]
    [InlineData(0.5d, 0d, 1d, 0d)]
    [InlineData(-0.5d, 0d, -1d, 0d)]
    public void NewtonRaphson_finds_quadratic_complex_roots(
        double initialReal,
        double initialImaginary,
        double expectedReal,
        double expectedImaginary)
    {
        ComplexRootResult result = ComplexRootFinder.NewtonRaphson(
            value => ComplexArithmetic.MultiplyScaled(value, value) - 1d,
            value => 2d * value,
            new Complex(initialReal, initialImaginary),
            1e-10d,
            100);

        Assert.True(result.Converged);
        Assert.InRange(result.Iterations, 1, 100);
        Assert.True(result.Residual < 1e-8d);
        AssertComplexEqual(expectedReal, expectedImaginary, result.Root, 8);
    }

    [Fact]
    public void NewtonRaphson_finds_complex_root_for_complex_polynomial()
    {
        ComplexRootResult result = ComplexRootFinder.NewtonRaphson(
            value => ComplexArithmetic.MultiplyScaled(value, value) + 1d,
            value => 2d * value,
            new Complex(0.5d, 0.5d),
            1e-10d,
            100);

        Assert.True(result.Converged);
        Assert.True(result.Residual < 1e-8d);
        AssertComplexEqual(0d, 1d, result.Root, 8);
    }

    [Fact]
    public void NewtonRaphson_stops_at_zero_derivative()
    {
        ComplexRootResult result = ComplexRootFinder.NewtonRaphson(
            value => ComplexArithmetic.MultiplyScaled(value, value) - 1d,
            _ => Complex.Zero,
            new Complex(2d, 0d),
            1e-10d,
            100);

        Assert.False(result.Converged);
        Assert.Equal(0, result.Iterations);
        AssertComplexEqual(2d, 0d, result.Root, 12);
        Assert.Equal(3d, result.Residual, 12);
    }

    [Fact]
    public void NewtonRaphson_reports_maximum_iteration_without_convergence()
    {
        ComplexRootResult result = ComplexRootFinder.NewtonRaphson(
            _ => Complex.One,
            _ => Complex.One,
            Complex.Zero,
            1e-10d,
            3);

        Assert.False(result.Converged);
        Assert.Equal(3, result.Iterations);
        Assert.Equal(1d, result.Residual, 12);
    }

    [Fact]
    public void NewtonRaphson_honors_large_tolerance()
    {
        ComplexRootResult result = ComplexRootFinder.NewtonRaphson(
            value => value - 2d,
            _ => Complex.One,
            Complex.Zero,
            10d,
            100);

        Assert.True(result.Converged);
        Assert.Equal(0, result.Iterations);
        AssertComplexEqual(2d, 0d, result.Root, 12);
        Assert.True(result.Residual < 1e-12d);
    }

    private static Complex Raise(Complex value, int degree)
    {
        Complex result = Complex.One;
        for (int i = 0; i < degree; i++)
        {
            result = ComplexArithmetic.MultiplyScaled(result, value);
        }
        return result;
    }

    private static bool IsPolynomialZero(Complex root, params Complex[] coefficients)
    {
        Complex result = Complex.Zero;
        for (int i = coefficients.Length - 1; i >= 0; i--)
        {
            result = ComplexArithmetic.MultiplyScaled(result, root) + coefficients[i];
        }

        return ComplexArithmetic.StableMagnitude(result) < 1e-8;
    }

    private static void AssertRootSet(Complex[] expected, Complex[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        bool[] matched = new bool[actual.Length];

        foreach (Complex expectedRoot in expected)
        {
            int matchIndex = -1;
            double bestDistance = double.PositiveInfinity;

            for (int i = 0; i < actual.Length; i++)
            {
                if (matched[i])
                {
                    continue;
                }

                double distance = ComplexArithmetic.StableMagnitude(actual[i] - expectedRoot);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    matchIndex = i;
                }
            }

            Assert.True(matchIndex >= 0);
            Assert.True(bestDistance < 1e-8,
                $"No matching root for {expectedRoot}; closest distance was {bestDistance}");
            matched[matchIndex] = true;
        }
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