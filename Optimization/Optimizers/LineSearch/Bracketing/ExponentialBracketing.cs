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
        double fStart = objective(start);
        double fRight = objective(start + _initialStep);
        if (fRight < fStart)
        {
            return BracketAlong(objective, start, start + _initialStep, _initialStep, fRight);
        }

        double fLeft = objective(start - _initialStep);
        if (fLeft < fStart)
        {
            return BracketAlong(objective, start, start - _initialStep, -_initialStep, fLeft);
        }

        return new Interval(start - _initialStep, start + _initialStep);
    }

    private Interval BracketAlong(Func<double, double> objective, double xPrev, double x, double h, double fx)
    {
        h *= 2;
        double xNext = x + h;
        double fxNext = objective(xNext);

        for (int i = 0; fx > fxNext && !_stopChecker.ShouldStop(i); i++)
        {
            h *= 2;
            xPrev = x;
            x = xNext;
            xNext = x + h;
            fx = fxNext;
            fxNext = objective(xNext);
        }

        return new Interval(Math.Min(xPrev, xNext), Math.Max(xPrev, xNext));
    }
}