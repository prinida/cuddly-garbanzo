using Optimization.Algebra.Base;
using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public sealed class MatrixFactory : IMatrixFactory
{
    public IMatrix Create(int rows, int columns) => new Matrix(rows, columns);
}
