namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IAnnealingStopChecker
{
    bool ShouldStop(int iteration, int stagnation, double temperature);
}
