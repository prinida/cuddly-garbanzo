using Optimization.Algebra.Fibonacci;
using Optimization.Optimizers.StopCriteria.Checkers;

namespace Optimization.Optimizers.FibonacciIterationsEstimation;

public sealed class FibonacciIterationEstimator : IFibonacciIterationEstimator
{
    private const int FibonacciShift = 2;

    private readonly IFibonacciCalculator _fibonacciCalculator;
    private readonly ILineSearchStopChecker _stopChecker;

    public FibonacciIterationEstimator(
        IFibonacciCalculator fibonacciCalculator,
        ILineSearchStopChecker stopChecker)
    {
        _fibonacciCalculator = fibonacciCalculator;
        _stopChecker = stopChecker;
    }

    public int Estimate(double left, double right)
    {
        double intervalWidth = right - left;

        for (int i = 1; ; i++)
        {
            double fibonacciNumber = _fibonacciCalculator.GetNumber(i + FibonacciShift);
            double shrunkRight = right - intervalWidth / fibonacciNumber;

            if (_stopChecker.ShouldStop(left, shrunkRight, i))
            {
                return i;
            }
        }
    }
}