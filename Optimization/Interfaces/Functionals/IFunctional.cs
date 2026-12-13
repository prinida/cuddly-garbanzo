using Optimization.Interfaces.Functions;

namespace Optimization.Interfaces.Functionals;

public interface IFunctional
{
    double Value(IFunction function);
}
