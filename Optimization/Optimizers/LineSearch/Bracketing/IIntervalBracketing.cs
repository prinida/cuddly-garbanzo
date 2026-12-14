namespace Optimization.Optimizers.LineSearch.Bracketing;

public interface IIntervalBracketing
{
    Interval Bracket(Func<double, double> objective, double start);
}