using Optimization.Algebra.Fibonacci;
using Optimization.Optimizers.FibonacciIterationsEstimation;
using Optimization.Optimizers.StopCriteria.Checkers;

namespace Optimization.Optimizers.LineSearch.Search;

public sealed class FibonacciLineSearch : ILineSearch
{
    private readonly IFibonacciCalculator _fibonacciCalculator;
    private readonly IFibonacciIterationEstimator _iterationEstimator;
    private readonly ILineSearchStopChecker _stopChecker;

    public FibonacciLineSearch(
        IFibonacciCalculator fibonacciCalculator,
        IFibonacciIterationEstimator iterationEstimator,
        ILineSearchStopChecker stopChecker)
    {
        _fibonacciCalculator = fibonacciCalculator;
        _iterationEstimator = iterationEstimator;
        _stopChecker = stopChecker;
    }

    public double FindMinimum(Func<double, double> objective, double left, double right)
    {
        int n = _iterationEstimator.Estimate(left, right);
        double fn2 = _fibonacciCalculator.GetNumber(n + 2);
        double intervalWidth = right - left;

        double ak = left, bk = right;
        double x1 = ComputePoint(ak, n, fn2, intervalWidth);
        double x2 = ak + bk - x1;
        double f1 = objective(x1), f2 = objective(x2);

        for (int i = 1; i <= n; i++)
        {
            if (_stopChecker.ShouldStop(ak, bk, i))
            {
                break;
            }

            if (f1 < f2)
            {
                bk = x2;
                x2 = x1;
                f2 = f1;
                x1 = ComputePoint(ak, n - i, fn2, intervalWidth);
                f1 = objective(x1);
            }
            else
            {
                ak = x1;
                x1 = x2;
                f1 = f2;
                x2 = ComputePoint(ak, n - i + 1, fn2, intervalWidth);
                f2 = objective(x2);
            }
        }

        return (x1 + x2) / 2;
    }

    private double ComputePoint(double basePoint, int fibIndex, double fn2, double width)
        => basePoint + _fibonacciCalculator.GetNumber(fibIndex) / fn2 * width;
}