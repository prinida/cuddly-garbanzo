using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;
using Optimization.Optimizers.Interfaces;

namespace Optimization.Optimizers.Base.Decorators;

public sealed class DimensionCheckingOptimizerDecorator : IOptimizer
{
    private readonly IOptimizer _inner;

    public DimensionCheckingOptimizerDecorator(IOptimizer inner) => _inner = inner;

    public IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector? minimumParameters = default,
        IVector? maximumParameters = default)
    {
        int dimension = initialParameters.Count;
        if (dimension == 0)
        {
            throw new ArgumentException("Dimension of parameters must be non zero.", nameof(initialParameters));
        }

        if (minimumParameters is not null && minimumParameters.Count != dimension)
        {
            throw new ArgumentException(
                $"Dimension of minimumParameters ({minimumParameters.Count}) " +
                $"does not match dimension of initialParameters ({dimension}).",
                nameof(minimumParameters));
        }

        if (maximumParameters is not null && maximumParameters.Count != dimension)
        {
            throw new ArgumentException(
                $"Dimension of maximumParameters ({maximumParameters.Count}) " +
                $"does not match dimension of initialParameters ({dimension}).",
                nameof(maximumParameters));
        }

        return _inner.Minimize(objective, function, initialParameters, minimumParameters, maximumParameters);
    } 
}