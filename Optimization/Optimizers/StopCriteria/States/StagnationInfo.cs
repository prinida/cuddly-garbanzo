namespace Optimization.Optimizers.StopCriteria.States;

public readonly struct StagnationInfo
{
    public int Counter { get; }

    public StagnationInfo(int counter) => Counter = counter;
}
