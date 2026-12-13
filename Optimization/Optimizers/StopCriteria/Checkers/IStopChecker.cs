namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IStopChecker
{
    bool ShouldStop(int iteration, int stagnation);
}
