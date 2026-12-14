using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public interface IMatrixFactory
{
    IMatrix Create(int rows, int columns);
}
