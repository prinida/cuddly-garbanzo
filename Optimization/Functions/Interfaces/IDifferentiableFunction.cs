using Optimization.Algebra.Interfaces;

namespace Optimization.Functions.Interfaces;

public interface IDifferentiableFunction
{
    IVector Gradient(IVector point);
}
