namespace Optimization.Optimizers.StopCriteria.States;

public readonly struct IterationInfo
{
    public int Iteration { get; }

    public IterationInfo(int iteration) => Iteration = iteration;
}