using Optimization.Interfaces.Algebra;

namespace Optimization.Interfaces.Functions;

public interface IFunction
{
    double Value(IVector point);
}
