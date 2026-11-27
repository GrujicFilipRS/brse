namespace BRSE.Core.Structures;

public readonly struct Complex : IEquatable<Complex>
{
    public double Real { get; }
    public double Imaginary { get; }

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public override string ToString()
        => $"{Real} + {Imaginary}i";

    public Complex Conjugate()
        => new(Real, -Imaginary);

    public double Magnitude()
        => Math.Sqrt(Real * Real + Imaginary * Imaginary);

    public static implicit operator Complex(double value)
        => new(value, 0d);

    public static Complex operator +(Complex a, Complex b)
        => new(a.Real + b.Real, a.Imaginary + b.Imaginary);

    public static Complex operator -(Complex a, Complex b)
        => new(a.Real - b.Real, a.Imaginary - b.Imaginary);

    public static Complex operator -(Complex a)
        => new(-a.Real, -a.Imaginary);

    public static Complex operator *(Complex a, Complex b)
        => new (
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real
        );

    public static Complex operator /(Complex a, Complex b)
    {
        double denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
        if (denominator == 0d)
        {
            throw new DivideByZeroException("Complex divisor cannot be zero.");
        }

        return new(
            (a.Real * b.Real + a.Imaginary * b.Imaginary) / denominator,
            (a.Imaginary * b.Real - a.Real * b.Imaginary) / denominator);
    }

    public static Complex operator /(Complex a, double scalar)
        => new(a.Real / scalar, a.Imaginary / scalar);

    public static bool operator ==(Complex a, Complex b)
        => a.Real == b.Real && a.Imaginary == b.Imaginary;

    public static bool operator !=(Complex a, Complex b)
        => !(a == b);

    public override bool Equals(object? obj)
        => obj is Complex complex && this == complex;

    public bool Equals(Complex other)
        => this == other;

    public override int GetHashCode()
        => HashCode.Combine(Real, Imaginary);
}