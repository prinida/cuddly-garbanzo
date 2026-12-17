using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.MatrixVectorMultipliers;

public interface IMatrixVectorMultiplier
{
    IVector Multiply(IMatrix matrix, IVector vector);
}
