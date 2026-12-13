using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class AnnealingStopChecker : IAnnealingStopChecker
{
    private readonly IStopChecker _stopChecker;
    private readonly IStopCriterion<TemperatureInfo> _temperature;

    public AnnealingStopChecker(
        IStopChecker stopChecker,
        IStopCriterion<TemperatureInfo> temperature)
    {
        _stopChecker = stopChecker;
        _temperature = temperature;
    }

    public bool ShouldStop(int iteration, int stagnation, double temperature)
        => _stopChecker.ShouldStop(iteration, stagnation)
        || _temperature.ShouldStop(new TemperatureInfo(temperature));
}
