using Optimization.Optimizers.StopCriteria.Checkers;

namespace Optimization.Optimizers.LineSearch.Bracketing;

public sealed class ExponentialBracketing : IIntervalBracketing
{
    private readonly double _initialStep;
    private readonly IIterationStopChecker _stopChecker;

    public ExponentialBracketing(
        double initialStep,
        IIterationStopChecker stopChecker)
    {
        _initialStep = initialStep;
        _stopChecker = stopChecker;
    }

    public Interval Bracket(Func<double, double> objective, double start)
    {
        double h;
        double xPrev = start;
        double x;

        double fx = objective(start);
        double fxNext = objective(start + _initialStep);

        if (fx > fxNext)
        {
            x = start + _initialStep;
            h = _initialStep;
        }
        else
        {
            x = start - _initialStep;
            h = -_initialStep;
        }

        h *= 2;
        double xNext = x + h;
        fx = objective(x);
        fxNext = objective(xNext);

        for (int i = 0; fx > fxNext && !_stopChecker.ShouldStop(i); i++)
        {
            h *= 2;
            xPrev = x;
            x = xNext;
            xNext = x + h;
            fx = fxNext;
            fxNext = objective(xNext);
        }

        return new Interval(xPrev, xNext);
    }
}