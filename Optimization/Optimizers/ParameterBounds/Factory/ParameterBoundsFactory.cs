using Optimization.Algebra.Interfaces;
using Optimization.Optimizers.ParameterBounds.Bounds;

namespace Optimization.Optimizers.ParameterBounds.Factory;

public class ParameterBoundsFactory : IParameterBoundsFactory
{
    private readonly Unbounded _unbounded;

    public ParameterBoundsFactory(Unbounded unbounded)
    {
        _unbounded = unbounded;
    }

    public IParameterBounds Create(IVector? min, IVector? max, int dimension)
    {
        if (min is null && max is null)
        {
            return _unbounded;
        }
        if (max is null)
        {
            return new LowerBound(min!);
        }
        if (min is null)
        {
            return new UpperBound(max);
        }

        for (int i = 0; i < dimension; i++)
        {
            if (min.Get(i) > max.Get(i))
            {
                throw new ArgumentException($"min[{i}] > max[{i}].");
            }
        }

        return new BoxBounds(min, max);
    }
}
