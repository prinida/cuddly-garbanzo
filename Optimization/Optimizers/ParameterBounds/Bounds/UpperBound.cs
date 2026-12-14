using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.ParameterBounds.Bounds;

public sealed class UpperBound : IParameterBounds
{
    private readonly IVector _max;

    internal UpperBound(IVector max) => _max = max;

    public double Clamp(double value, int index) => Math.Min(_max.Get(index), value);
}
