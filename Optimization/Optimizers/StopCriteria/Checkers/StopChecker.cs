using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class StopChecker : IStopChecker
{
    private readonly IStopCriterion<IterationInfo> _iteration;
    private readonly IStopCriterion<StagnationInfo> _stagnation;

    public StopChecker(
        IStopCriterion<IterationInfo> iteration,
        IStopCriterion<StagnationInfo> stagnation)
    {
        _iteration = iteration;
        _stagnation = stagnation;
    }

    public bool ShouldStop(int iteration, int stagnation)
        => _iteration.ShouldStop(new IterationInfo(iteration))
        || _stagnation.ShouldStop(new StagnationInfo(stagnation));
}
