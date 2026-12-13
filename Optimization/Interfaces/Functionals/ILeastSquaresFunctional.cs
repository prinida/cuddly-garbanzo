using Optimization.Interfaces.Algebra;
using Optimization.Interfaces.Functions;

namespace Optimization.Interfaces.Functionals;

public interface ILeastSquaresFunctional
{
    IVector Residual(IFunction function);

    IMatrix Jacobian(IFunction function);
}
