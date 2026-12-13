using Optimization.Algebra.Interfaces;
using Optimization.Optimizers.ParameterBounds.Bounds;

namespace Optimization.Optimizers.ParameterBounds.Factory;

public interface IParameterBoundsFactory
{
    IParameterBounds Create(IVector? min, IVector? max, int dimension);
}
