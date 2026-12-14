using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals.Interfaces;

public interface IDifferentiableFunctional : IFunctional
{
    IVector Gradient(IFunction function);
}
