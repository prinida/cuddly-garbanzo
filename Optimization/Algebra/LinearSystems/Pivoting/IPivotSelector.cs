using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.Pivoting;

public interface IPivotSelector
{
    int SelectPivotRow(IMatrix matrix, int column, int startRow);
}
