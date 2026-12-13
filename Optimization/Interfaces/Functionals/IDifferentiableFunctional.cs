using Optimization.Interfaces.Algebra;
using Optimization.Interfaces.Functions;

namespace Optimization.Interfaces.Functionals;

public interface IDifferentiableFunctional
{
    IVector Gradient(IFunction function);
}
