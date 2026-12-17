using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Base;

public sealed class Vector : IVector
{
    private readonly double[] _values;

    public Vector(int count)
    {
        _values = new double[count];
    }

    public Vector(params double[] values)
    {
        _values = (double[])values.Clone();
    }

    public int Count => _values.Length;

    public double Get(int index) => _values[index];

    public void Set(int index, double value) => _values[index] = value;

    public IVector Add(IVector other)
    {
        EnsureSameDimension(other);

        var result = new Vector(Count);
        for (int i = 0; i < Count; i++)
        {
            result.Set(i, Get(i) + other.Get(i));
        }
        return result;
    }

    public IVector Subtract(IVector other)
    {
        EnsureSameDimension(other);

        var result = new Vector(Count);
        for (int i = 0; i < Count; i++)
        {
            result.Set(i, Get(i) - other.Get(i));
        }
        return result;
    }

    public IVector Scale(double factor)
    {
        var result = new Vector(Count);
        for (int i = 0; i < Count; i++)
        {
            result.Set(i, Get(i) * factor);
        }
        return result;
    }

    public IVector Negate() => Scale(-1);

    public double Norm() => Math.Sqrt(NormSquared());

    public double NormSquared()
    {
        double sum = 0.0;
        foreach (double value in _values)
        {
            sum += value * value;
        }
        return sum;
    }

    public IVector Clone() => new Vector(_values);

    private void EnsureSameDimension(IVector other)
    {
        if (other.Count != Count)
        {
            throw new ArgumentException(
                $"Vector dimension mismatch: expected {Count}, got {other.Count}.",
                nameof(other));
        }
    }
}
