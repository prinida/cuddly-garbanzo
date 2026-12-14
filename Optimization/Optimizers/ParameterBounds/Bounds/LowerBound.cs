using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.ParameterBounds.Bounds;

public sealed class LowerBound : IParameterBounds
{
    private readonly IVector _min;

    public LowerBound(IVector min) => _min = min;

    public double Clamp(double value, int index) => Math.Max(_min.Get(index), value);
}