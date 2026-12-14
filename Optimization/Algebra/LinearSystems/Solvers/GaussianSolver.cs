using Optimization.Algebra.Interfaces;
using Optimization.Algebra.LinearSystems.BackSubstitution;
using Optimization.Algebra.LinearSystems.AugmentedMatrixBuilders;
using Optimization.Algebra.LinearSystems.Pivoting;

namespace Optimization.Algebra.LinearSystems.Solvers;

public sealed class GaussianSolver : ILinearSystemSolver
{
    private readonly IAugmentedMatrixBuilder _augmentedMatrixBuilder;
    private readonly IPivotSelector _pivotSelector;
    private readonly IBackSubstitutor _backSubstitutor;

    public GaussianSolver(
        IAugmentedMatrixBuilder augmentedMatrixBuilder,
        IPivotSelector pivotSelector,
        IBackSubstitutor backSubstitutor)
    {
        _augmentedMatrixBuilder = augmentedMatrixBuilder;
        _pivotSelector = pivotSelector;
        _backSubstitutor = backSubstitutor;
    }

    public IVector Solve(IMatrix matrix, IVector rightPart)
    {
        int size = matrix.Rows;
        var augmented = _augmentedMatrixBuilder.Build(matrix, rightPart);

        for (int column = 0; column < size; column++)
        {
            int pivotRow = _pivotSelector.SelectPivotRow(augmented, column, column);
            if (pivotRow != column)
            {
                augmented.SwapRows(pivotRow, column);
            }

            for (int row = column + 1; row < size; row++)
            {
                double factor = augmented.Get(row, column) / augmented.Get(column, column);
                if (factor == 0)
                {
                    continue;
                }
                augmented.SubtractScaledRow(row, column, factor);
            }
        }

        return _backSubstitutor.BackSubstitute(augmented);
    }
}
