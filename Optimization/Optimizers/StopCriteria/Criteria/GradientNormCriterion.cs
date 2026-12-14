using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Criteria;

public sealed class GradientNormCriterion : IStopCriterion<GradientInfo>
{
    private readonly double _tolerance;

    public GradientNormCriterion(double tolerance) => _tolerance = tolerance;

    public bool ShouldStop(GradientInfo gradientInfo) => gradientInfo.Gradient.Norm() < _tolerance;
}