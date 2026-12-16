using Optimization.Algebra.Interfaces;

namespace Optimization.Functions.Interfaces;

public interface IDifferentiableFunction : IFunction
{
    IVector Gradient(IVector point);
}
