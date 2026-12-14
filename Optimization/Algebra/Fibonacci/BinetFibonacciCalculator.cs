using Optimization.Algebra.NumericConstants;

namespace Optimization.Algebra.Fibonacci;

public class BinetFibonacciCalculator : IFibonacciCalculator
{
    private const double Phi = (1 + Constants.Sqrt5) / 2;
    private const double Psi = (1 - Constants.Sqrt5) / 2;

    public double GetNumber(int n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "n must be positive or zero");
        }

        return (Math.Pow(Phi, n) - Math.Pow(Psi, n)) / Constants.Sqrt5;
    }
}