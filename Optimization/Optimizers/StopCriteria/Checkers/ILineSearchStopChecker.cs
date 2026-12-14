namespace Optimization.Optimizers.StopCriteria.Checkers;

public interface ILineSearchStopChecker
{
    bool ShouldStop(double left, double right, int iteration);
}