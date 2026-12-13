using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals.Interfaces;

public interface IDifferentiableFunctional
{
    IVector Gradient(IFunction function);
}
