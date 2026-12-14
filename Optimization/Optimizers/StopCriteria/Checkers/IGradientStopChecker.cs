using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IGradientStopChecker
{
    bool ShouldStop(IVector gradient, int iteration);
}
