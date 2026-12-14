using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.MatrixVectorMultipliers;

public sealed class MatrixVectorMultiplier : IMatrixVectorMultiplier
{
    private readonly IVectorFactory _vectorFactory;

    public MatrixVectorMultiplier(IVectorFactory vectorFactory) => _vectorFactory = vectorFactory;

    public IVector Multiply(IMatrix matrix, IVector vector)
    {
        int rows = matrix.Rows;
        int columns = matrix.Columns;
        var result = _vectorFactory.Create(rows);

        for (int row = 0; row < rows; row++)
        {
            var rowValues = matrix.GetRow(row);
            double value = 0;

            for (int column = 0; column < columns; column++)
            {
                value += rowValues.Get(column) * vector.Get(column);
            }

            result.Set(row, value);
        }

        return result;
    }
}
