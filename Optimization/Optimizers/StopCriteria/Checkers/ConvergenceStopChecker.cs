using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class ConvergenceStopChecker : IConvergenceStopChecker
{
    private readonly IIterationStopChecker _iterationStopChecker;
    private readonly IStopCriterion<StagnationInfo> _stagnation;

    public ConvergenceStopChecker(
        IIterationStopChecker iterationStopChecker,
        IStopCriterion<StagnationInfo> stagnation)
    {
        _iterationStopChecker = iterationStopChecker;
        _stagnation = stagnation;
    }

    public bool ShouldStop(int iteration, int stagnation)
        => _iterationStopChecker.ShouldStop(iteration)
           || _stagnation.ShouldStop(new StagnationInfo(stagnation));
}
