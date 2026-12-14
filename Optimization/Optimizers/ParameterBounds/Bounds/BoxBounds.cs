using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.ParameterBounds.Bounds;

public sealed class BoxBounds : IParameterBounds
{
    private readonly IVector _min;
    private readonly IVector _max;

    public BoxBounds(IVector min, IVector max)
    {
        _min = min;
        _max = max;
    }

    public double Clamp(double value, int index) => Math.Clamp(value, _min.Get(index), _max.Get(index));
}
