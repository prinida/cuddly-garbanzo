using Optimization.Algebra.Interfaces;
using Optimization.Algebra.LinearSystems.Solvers;

namespace Optimization.Algebra.LinearSystems.Decorators;

public sealed class LinearSystemCheckingDecorator : ILinearSystemSolver
{
    private readonly ILinearSystemSolver _inner;

    public LinearSystemCheckingDecorator(ILinearSystemSolver inner) => _inner = inner;

    public IVector Solve(IMatrix matrix, IVector rightPart)
    {
        int size = matrix.Rows;
        if (size == 0)
        {
            throw new ArgumentException("Matrix must not be empty.", nameof(matrix));
        }
        if (matrix.Columns != size)
        {
            throw new ArgumentException("Matrix must be square.", nameof(matrix));
        }
        if (rightPart.Count != size)
        {
            throw new ArgumentException(
                $"Dimension of rightPart ({rightPart.Count}) does not match matrix size ({size}).",
                nameof(rightPart));
        }

        return _inner.Solve(matrix, rightPart);
    }
}
