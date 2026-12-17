using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.AugmentedMatrixBuilders;

public sealed class AugmentedMatrixBuilder : IAugmentedMatrixBuilder
{
    private readonly IMatrixFactory _matrixFactory;

    public AugmentedMatrixBuilder(IMatrixFactory matrixFactory) => _matrixFactory = matrixFactory;

    public IMatrix Build(IMatrix matrix, IVector rightPart)
    {
        int rows = matrix.Rows;
        int columns = matrix.Columns;
        var augmented = _matrixFactory.Create(rows, columns + 1);

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                augmented.Set(row, column, matrix.Get(row, column));
            }
            augmented.Set(row, columns, rightPart.Get(row));
        }

        return augmented;
    }
}
