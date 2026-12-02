using System.Numerics;
using BRSE.Core.Structures;
using BrseComplex = BRSE.Core.Structures.Complex;
using BrseQuaternion = BRSE.Core.Structures.Quaternion;
using BrseVector2 = BRSE.Core.Structures.Vector2;
using BrseVector3 = BRSE.Core.Structures.Vector3;
using BrseVector4 = BRSE.Core.Structures.Vector4;

namespace BRSE.Core.Tests.Structures;

public class OperatorInterfacesTests
{
    [Fact]
    public void Vectors_implement_generic_operator_interfaces()
    {
        Assert.Equal(new BrseVector2(2d, 4d), Add(new BrseVector2(1d, 2d), new BrseVector2(1d, 2d)));
        Assert.Equal(new BrseVector3(0d, 0d, 0d), Negate(new BrseVector3(0d, 0d, 0d)));
        Assert.Equal(new BrseVector4(2d, 4d, 6d, 8d), Scale(new BrseVector4(1d, 2d, 3d, 4d), 2d));
    }

    [Fact]
    public void Complex_and_quaternion_implement_algebraic_operator_interfaces()
    {
        BrseComplex complexSum = Multiply(new BrseComplex(1d, 2d), new BrseComplex(3d, 4d));
        Assert.Equal(new BrseComplex(-5d, 10d), complexSum);

        BrseQuaternion quaternionSum = Add(
            new BrseQuaternion(1d, 2d, 3d, 4d),
            new BrseQuaternion(4d, 3d, 2d, 1d));
        Assert.Equal(new BrseQuaternion(5d, 5d, 5d, 5d), quaternionSum);
    }

    [Fact]
    public void Matrices_implement_scalar_and_matrix_multiplication_interfaces()
    {
        Matrix2x2 matrix = Multiply(
            new Matrix2x2(1d, 2d, 3d, 4d),
            new Matrix2x2(2d, 0d, 0d, 2d));

        Assert.Equal(new Matrix2x2(2d, 4d, 6d, 8d), matrix);
    }

    [Fact]
    public void Tensor_implements_generic_vector_operator_interfaces()
    {
        Tensor left = new(2);
        Tensor right = new(2);
        left[0] = 1d;
        left[1] = 2d;
        right[0] = 3d;
        right[1] = 4d;

        Tensor sum = Add(left, right);

        Assert.Equal(4d, sum[0]);
        Assert.Equal(6d, sum[1]);
    }

    private static T Add<T>(T left, T right)
        where T : IAdditionOperators<T, T, T> =>
        left + right;

    private static T Negate<T>(T value)
        where T : IUnaryNegationOperators<T, T> =>
        -value;

    private static T Scale<T>(T value, double scalar)
        where T : IMultiplyOperators<T, double, T> =>
        value * scalar;

    private static T Multiply<T>(T left, T right)
        where T : IMultiplyOperators<T, T, T> =>
        left * right;
}
