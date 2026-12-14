namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IConvergenceStopChecker
{
    bool ShouldStop(int iteration, int stagnation);
}
