using BRSE.Core.Structures;
using BRSE.Numerics.TensorNumerics;

namespace BRSE.Numerics.Tests.TensorNumerics;

public class TensorMultiplicationTests
{
    [Fact]
    public void TensorProduct_multiplies_vectors_into_outer_product()
    {
        Tensor a = TensorWithValues(new[] { 2 }, 1d, 2d);
        Tensor b = TensorWithValues(new[] { 3 }, 3d, 4d, 5d);

        Tensor result = TensorMultiplication.TensorProduct(a, b);

        AssertTensor(result, new[] { 2, 3 }, 3d, 4d, 5d, 6d, 8d, 10d);
    }

    [Fact]
    public void TensorProduct_concatenates_shapes_for_different_ranks()
    {
        Tensor a = TensorWithValues(new[] { 2, 2 }, 1d, 2d, 3d, 4d);
        Tensor b = TensorWithValues(new[] { 2 }, 5d, 6d);

        Tensor result = TensorMultiplication.TensorProduct(a, b);

        AssertTensor(result, new[] { 2, 2, 2 }, 5d, 6d, 10d, 12d, 15d, 18d, 20d, 24d);
    }

    private static Tensor TensorWithValues(int[] shape, params double[] values)
    {
        Tensor tensor = new(shape);

        for (int offset = 0; offset < values.Length; offset++)
        {
            int remainingOffset = offset;
            int[] indices = new int[shape.Length];

            for (int dimension = shape.Length - 1; dimension >= 0; dimension--)
            {
                indices[dimension] = remainingOffset % shape[dimension];
                remainingOffset /= shape[dimension];
            }

            tensor[indices] = values[offset];
        }

        return tensor;
    }

    private static void AssertTensor(Tensor actual, int[] expectedShape, params double[] expectedValues)
    {
        Assert.Equal(expectedShape, actual.Shape);
        Assert.Equal(expectedValues.Length, actual.Size);

        for (int offset = 0; offset < expectedValues.Length; offset++)
        {
            int remainingOffset = offset;
            int[] indices = new int[expectedShape.Length];

            for (int dimension = expectedShape.Length - 1; dimension >= 0; dimension--)
            {
                indices[dimension] = remainingOffset % expectedShape[dimension];
                remainingOffset /= expectedShape[dimension];
            }

            Assert.Equal(expectedValues[offset], actual[indices]);
        }
    }
}
