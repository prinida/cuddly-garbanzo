using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Criteria;

public sealed class TemperatureCriterion : IStopCriterion<TemperatureInfo>
{
    private readonly double _minTemperature;

    public TemperatureCriterion(double minTemperature) => _minTemperature = minTemperature;

    public bool ShouldStop(TemperatureInfo info) => info.Value < _minTemperature;
}
