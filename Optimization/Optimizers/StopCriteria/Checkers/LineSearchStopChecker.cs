using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class LineSearchStopChecker : ILineSearchStopChecker
{
    private readonly IIterationStopChecker _iterationStopChecker;
    private readonly IStopCriterion<IntervalInfo> _interval;
    
    public LineSearchStopChecker(
        IIterationStopChecker iterationStopChecker,
        IStopCriterion<IntervalInfo> interval)
    {
        _iterationStopChecker = iterationStopChecker;
        _interval = interval;
    }

    public bool ShouldStop(double left, double right, int iteration) =>
        _iterationStopChecker.ShouldStop(iteration)
        || _interval.ShouldStop(new IntervalInfo(left, right));
}