using Optimization.Algebra.Interfaces;
using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class GradientStopChecker : IGradientStopChecker
{
    private readonly IIterationStopChecker _iteration;
    private readonly IStopCriterion<GradientInfo> _gradientNorm;

    public GradientStopChecker(
        IIterationStopChecker iteration,
        IStopCriterion<GradientInfo> gradientNorm)
    {
        _iteration = iteration;
        _gradientNorm = gradientNorm;
    }

    public bool ShouldStop(IVector gradient, int iteration) =>
        _iteration.ShouldStop(iteration)
        || _gradientNorm.ShouldStop(new GradientInfo(gradient));
}
