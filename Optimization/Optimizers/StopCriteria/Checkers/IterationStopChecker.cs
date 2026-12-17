using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class IterationStopChecker : IIterationStopChecker
{
    private readonly IStopCriterion<IterationInfo> _iteration;

    public IterationStopChecker(IStopCriterion<IterationInfo> iteration)
    {
        _iteration = iteration;
    }

    public bool ShouldStop(int iteration)
        => _iteration.ShouldStop(new IterationInfo(iteration));
}