using Optimization.Algebra.Interfaces;
using Optimization.Algebra.NumericConstants;

namespace Optimization.Algebra.LinearSystems.Pivoting;

public sealed class PartialPivotSelector : IPivotSelector
{
    private readonly double _tolerance;

    public PartialPivotSelector(double tolerance = Constants.SingularityThreshold) => _tolerance = tolerance;

    public int SelectPivotRow(IMatrix matrix, int column, int startRow)
    {
        var columnValues = matrix.GetColumn(column);
        int pivotRow = startRow;
        double pivotMagnitude = Math.Abs(columnValues.Get(startRow));

        for (int row = startRow + 1; row < matrix.Rows; row++)
        {
            double candidateMagnitude = Math.Abs(columnValues.Get(row));

            if (candidateMagnitude > pivotMagnitude)
            {
                pivotMagnitude = candidateMagnitude;
                pivotRow = row;
            }
        }

        if (pivotMagnitude < _tolerance)
        {
            throw new InvalidOperationException("Matrix is singular.");
        }

        return pivotRow;
    }
}
