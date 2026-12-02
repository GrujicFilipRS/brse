using System.Numerics;

namespace BRSE.Core.Structures;

public sealed class Tensor :
    IAdditionOperators<Tensor, Tensor, Tensor>,
    ISubtractionOperators<Tensor, Tensor, Tensor>,
    IUnaryNegationOperators<Tensor, Tensor>,
    IMultiplyOperators<Tensor, double, Tensor>,
    IDivisionOperators<Tensor, double, Tensor>
{
    private readonly double[] _data;
    private readonly int[] _shape;
    private readonly int[] _strides;

    public int Rank => _shape.Length;
    public int Size => _data.Length;

    public IReadOnlyList<int> Shape => _shape;

    public Tensor(params int[] shape)
    {
        if (shape == null || shape.Length == 0)
            throw new ArgumentException("Shape must be a non-empty array of positive integers.", nameof(shape));

        foreach (var dim in shape)
            if (dim <= 0)
                throw new ArgumentException("All dimensions must be positive integers.", nameof(shape));

        _shape = (int[]) shape.Clone();
        _strides = CalculateStrides(_shape);

        _data = new double[shape.Aggregate(1, (a, b) => a * b)];
    }

    private static int[] CalculateStrides(int[] shape)
    {
        int[] strides = new int[shape.Length];
        int stride = 1;

        for (int i = shape.Length - 1; i >= 0; i--)
        {
            strides[i] = stride;
            stride *= shape[i];
        }

        return strides;
    }

    private int GetOffset(params int[] indices)
    {
        if (indices.Length != Rank)
            throw new ArgumentException("Incorrect number of indices.");

        int offset = 0;

        for (int i = 0; i < Rank; i++)
        {
            if (indices[i] < 0 || indices[i] >= _shape[i])
                throw new IndexOutOfRangeException();

            offset += indices[i] * _strides[i];
        }

        return offset;
    }

    public double this[params int[] indices]
    {
        get => _data[GetOffset(indices)];
        set => _data[GetOffset(indices)] = value;
    }

    public static Tensor operator +(Tensor a, Tensor b)
    {
        if (!a.Shape.SequenceEqual(b.Shape))
            throw new InvalidOperationException("Tensors must have the same shape for addition.");

        Tensor result = new (a.Shape.ToArray());

        for (int i = 0; i < a.Size; i++)
            result._data[i] = a._data[i] + b._data[i];

        return result;
    }

    public static Tensor operator -(Tensor a, Tensor b)
    {
        if (!a.Shape.SequenceEqual(b.Shape))
            throw new InvalidOperationException("Tensors must have the same shape for subtraction.");

        Tensor result = new (a.Shape.ToArray());

        for (int i = 0; i < a.Size; i++)
            result._data[i] = a._data[i] - b._data[i];

        return result;
    }

    public static Tensor operator -(Tensor a)
    {
        Tensor result = new (a.Shape.ToArray());

        for (int i = 0; i < a.Size; i++)
            result._data[i] = -a._data[i];

        return result;
    }

    public static Tensor operator *(Tensor a, double scalar)
    {
        Tensor result = new (a.Shape.ToArray());

        for (int i = 0; i < a.Size; i++)
            result._data[i] = a._data[i] * scalar;

        return result;
    }

    public static Tensor operator *(double scalar, Tensor a)
        => a * scalar;
    
    public static Tensor operator /(Tensor a, double scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("Cannot divide by zero.");

        Tensor result = new (a.Shape.ToArray());

        for (int i = 0; i < a.Size; i++)
            result._data[i] = a._data[i] / scalar;

        return result;
    }

    public override string ToString()
        => $"Tensor(shape: [{string.Join(", ", _shape)}], data: [{string.Join(", ", _data)}])";
}