using Optimization.Interfaces.Algebra;

namespace Optimization.Interfaces.Functions;

public interface IParametricFunction
{
    IFunction Bind(IVector parameters);
}
