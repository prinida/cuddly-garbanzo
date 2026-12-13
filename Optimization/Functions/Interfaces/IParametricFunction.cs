using Optimization.Algebra.Interfaces;

namespace Optimization.Functions.Interfaces;

public interface IParametricFunction
{
    IFunction Bind(IVector parameters);
}
