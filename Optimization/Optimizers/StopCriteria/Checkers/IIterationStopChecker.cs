namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface IIterationStopChecker
{
    bool ShouldStop(int iteration);
}