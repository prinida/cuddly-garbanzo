namespace Optimization.Optimizers.LineSearch.Bracketing;

public readonly struct Interval
{
    public double Left { get; }
    
    public double Right { get; }

    public Interval(double left, double right)
    {
        Left = left;
        Right = right;
    }
}