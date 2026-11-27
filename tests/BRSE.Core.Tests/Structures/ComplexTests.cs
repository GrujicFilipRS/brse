using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class ComplexTests
{
    [Fact]
    public void Complex_supports_arithmetic_and_equality()
    {
        Complex a = new(1d, 2d);
        Complex b = new(3d, 4d);

        Assert.Equal(new Complex(4d, 6d), a + b);
        Assert.Equal(new Complex(-2d, -2d), a - b);
        Assert.Equal(new Complex(-5d, 10d), a * b);
        Assert.Equal(new Complex(0.44d, 0.08d), a / b);
        Assert.Equal(new Complex(0.5d, 1d), a / 2d);
        Assert.True(a == new Complex(1d, 2d));
        Assert.True(a != b);
        Assert.True(a.Equals((object)new Complex(1d, 2d)));
    }
}
