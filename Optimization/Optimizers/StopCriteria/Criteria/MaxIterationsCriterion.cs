using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Criteria;

public sealed class MaxIterationsCriterion : IStopCriterion<IterationInfo>
{
    private readonly int _maxIterations;

    public MaxIterationsCriterion(int maxIterations) => _maxIterations = maxIterations;

    public bool ShouldStop(IterationInfo info) => info.Iteration >= _maxIterations;
}