using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals.Interfaces;

public interface ILeastSquaresFunctional
{
    IVector Residual(IFunction function);

    IMatrix Jacobian(IFunction function);
}
