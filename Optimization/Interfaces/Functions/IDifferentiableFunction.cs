using Optimization.Interfaces.Algebra;

namespace Optimization.Interfaces.Functions;

public interface IDifferentiableFunction
{
    IVector Gradient(IVector point);
}
