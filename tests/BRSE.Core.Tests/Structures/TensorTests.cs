using BRSE.Core.Structures;

namespace BRSE.Core.Tests.Structures;

public class TensorTests
{
    [Fact]
    public void Constructor_sets_shape_rank_and_size()
    {
        Tensor tensor = new(2, 3, 4);

        Assert.Equal(3, tensor.Rank);
        Assert.Equal(24, tensor.Size);
        Assert.Equal(new[] { 2, 3, 4 }, tensor.Shape);
        Assert.Equal(
            "Tensor(shape: [2, 3, 4], data: [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0])",
            tensor.ToString());
    }

    [Fact]
    public void Constructor_rejects_null_empty_and_non_positive_shapes()
    {
        Assert.Throws<ArgumentException>(() => new Tensor((int[])null!));
        Assert.Throws<ArgumentException>(() => new Tensor());
        Assert.Throws<ArgumentException>(() => new Tensor(2, 0));
        Assert.Throws<ArgumentException>(() => new Tensor(-1));
    }

    [Fact]
    public void Indexer_supports_setting_and_reading_values_in_row_major_order()
    {
        Tensor tensor = new(2, 3);

        tensor[0, 0] = 1d;
        tensor[0, 2] = 2d;
        tensor[1, 1] = 3d;

        Assert.Equal(1d, tensor[0, 0]);
        Assert.Equal(2d, tensor[0, 2]);
        Assert.Equal(3d, tensor[1, 1]);
        Assert.Equal(0d, tensor[1, 2]);
    }

    [Fact]
    public void Indexer_rejects_incorrect_index_counts_and_out_of_range_indices()
    {
        Tensor tensor = new(2, 3);

        Assert.Throws<ArgumentException>(() => tensor[0]);
        Assert.Throws<ArgumentException>(() => tensor[0, 0, 0]);
        Assert.Throws<IndexOutOfRangeException>(() => tensor[-1, 0]);
        Assert.Throws<IndexOutOfRangeException>(() => tensor[0, 3]);
    }

    [Fact]
    public void Arithmetic_operators_support_addition_subtraction_and_unary_negation()
    {
        Tensor a = TensorWithValues(2, 2, 1d, 2d, 3d, 4d);
        Tensor b = TensorWithValues(2, 2, 4d, 3d, 2d, 1d);

        Tensor sum = a + b;
        Tensor difference = a - b;
        Tensor negative = -a;

        AssertTensor(sum, 2, 2, 5d, 5d, 5d, 5d);
        AssertTensor(difference, 2, 2, -3d, -1d, 1d, 3d);
        AssertTensor(negative, 2, 2, -1d, -2d, -3d, -4d);
        Assert.False(ReferenceEquals(a, sum));
    }

    [Fact]
    public void Arithmetic_operators_support_scalar_multiplication_and_division()
    {
        Tensor tensor = TensorWithValues(2, 2, 1d, 2d, 3d, 4d);

        AssertTensor(tensor * 2d, 2, 2, 2d, 4d, 6d, 8d);
        AssertTensor(2d * tensor, 2, 2, 2d, 4d, 6d, 8d);
        AssertTensor(tensor / 2d, 2, 2, 0.5d, 1d, 1.5d, 2d);
    }

    [Fact]
    public void Shape_sensitive_operations_reject_mismatched_shapes()
    {
        Tensor a = new(2, 2);
        Tensor b = new(4);

        Assert.Throws<InvalidOperationException>(() => a + b);
        Assert.Throws<InvalidOperationException>(() => a - b);
    }

    [Fact]
    public void Scalar_division_rejects_zero()
    {
        Tensor tensor = new(2, 2);

        Assert.Throws<DivideByZeroException>(() => tensor / 0d);
    }

    [Fact]
    public void ToString_returns_shape_and_data()
    {
        Tensor tensor = TensorWithValues(2, 2, 1d, 2d, 3d, 4d);

        Assert.Equal("Tensor(shape: [2, 2], data: [1, 2, 3, 4])", tensor.ToString());
    }

    private static Tensor TensorWithValues(int rows, int columns, params double[] values)
    {
        Tensor tensor = new(rows, columns);

        int valueIndex = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
                tensor[row, column] = values[valueIndex++];
        }

        return tensor;
    }

    private static void AssertTensor(
        Tensor actual,
        int rows,
        int columns,
        params double[] expected)
    {
        Assert.Equal(rows * columns, actual.Size);
        Assert.Equal(new[] { rows, columns }, actual.Shape);

        int expectedIndex = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
                Assert.Equal(expected[expectedIndex++], actual[row, column], 10);
        }
    }
}