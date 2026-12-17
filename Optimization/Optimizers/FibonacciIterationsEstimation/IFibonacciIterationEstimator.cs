namespace Optimization.Optimizers.FibonacciIterationsEstimation;

public interface IFibonacciIterationEstimator
{
    int Estimate(double left, double right);
}