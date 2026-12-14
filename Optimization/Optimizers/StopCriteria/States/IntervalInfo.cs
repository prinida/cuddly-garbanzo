namespace Optimization.Optimizers.StopCriteria.States;

public readonly struct IntervalInfo
{
    public double Left { get; }
    
    public double Right { get; }

    public IntervalInfo(double left, double right)
    {
        Left = left;
        Right = right;
    }
}