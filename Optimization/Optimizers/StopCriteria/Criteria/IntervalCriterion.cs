using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Criteria;

public sealed class IntervalCriterion : IStopCriterion<IntervalInfo>
{
    private readonly double _tolerance;

    public IntervalCriterion(double tolerance)
    {
        _tolerance = tolerance;
    }
    
    public bool ShouldStop(IntervalInfo info) => info.Right - info.Left <= _tolerance;
}