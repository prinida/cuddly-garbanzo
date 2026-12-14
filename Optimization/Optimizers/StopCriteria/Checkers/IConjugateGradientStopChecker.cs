using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IConjugateGradientStopChecker
{
    bool ShouldStop(IVector gradient, int iteration);
}