using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Optimizers.Interfaces;

public interface IOptimizer
{
    IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector? minimumParameters = default,
        IVector? maximumParameters = default);
}
