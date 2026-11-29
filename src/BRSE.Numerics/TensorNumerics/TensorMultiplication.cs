using BRSE.Core.Structures;

namespace BRSE.Numerics.TensorNumerics;

public static class TensorMultiplication
{
    public static Tensor TensorProduct(Tensor a, Tensor b)
    {
        int[] resultShape = a.Shape.Concat(b.Shape).ToArray();
        Tensor result = new(resultShape);
        int[] resultIndices = new int[resultShape.Length];

        for (int aOffset = 0; aOffset < a.Size; aOffset++)
        {
            int[] aIndices = GetIndices(aOffset, a.Shape);

            for (int bOffset = 0; bOffset < b.Size; bOffset++)
            {
                int[] bIndices = GetIndices(bOffset, b.Shape);
                Array.Copy(aIndices, resultIndices, aIndices.Length);
                Array.Copy(bIndices, 0, resultIndices, aIndices.Length, bIndices.Length);
                result[resultIndices] = a[aIndices] * b[bIndices];
            }
        }

        return result;
    }

    private static int[] GetIndices(int offset, IReadOnlyList<int> shape)
    {
        int[] indices = new int[shape.Count];

        for (int dimension = shape.Count - 1; dimension >= 0; dimension--)
        {
            indices[dimension] = offset % shape[dimension];
            offset /= shape[dimension];
        }

        return indices;
    }
}