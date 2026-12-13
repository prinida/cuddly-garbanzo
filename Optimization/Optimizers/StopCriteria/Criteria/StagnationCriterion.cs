using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Criteria;

public sealed class StagnationCriterion : IStopCriterion<StagnationInfo>
{
    private readonly int _maxStagnation;

    public StagnationCriterion(int maxStagnation) => _maxStagnation = maxStagnation;

    public bool ShouldStop(StagnationInfo info) => info.Counter >= _maxStagnation;
}
