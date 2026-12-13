using Optimization.Interfaces.Algebra;
using Optimization.Interfaces.Functionals;
using Optimization.Interfaces.Functions;

namespace Optimization.Interfaces.Optimizators;

public interface IOptimizator
{
    IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector minimumParameters = default,
        IVector maximumParameters = default);
}
