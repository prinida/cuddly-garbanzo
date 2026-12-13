using Optimization.Algebra.Interfaces;

namespace Optimization.Functions.Interfaces;

public interface IFunction
{
    double Value(IVector point);
}
