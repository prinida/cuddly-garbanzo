using Optimization.Functions.Interfaces;

namespace Optimization.Functionals.Interfaces;

public interface IFunctional
{
    double Value(IFunction function);
}
