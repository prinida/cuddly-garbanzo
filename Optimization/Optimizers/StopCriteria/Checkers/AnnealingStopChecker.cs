using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.StopCriteria.States;

namespace Optimization.Optimizers.StopCriteria.Checkers;

public sealed class AnnealingStopChecker : IAnnealingStopChecker
{
    private readonly IConvergenceStopChecker _convergenceStopChecker;
    private readonly IStopCriterion<TemperatureInfo> _temperature;

    public AnnealingStopChecker(
        IConvergenceStopChecker convergenceStopChecker,
        IStopCriterion<TemperatureInfo> temperature)
    {
        _convergenceStopChecker = convergenceStopChecker;
        _temperature = temperature;
    }

    public bool ShouldStop(int iteration, int stagnation, double temperature)
        => _convergenceStopChecker.ShouldStop(iteration, stagnation)
        || _temperature.ShouldStop(new TemperatureInfo(temperature));
}
