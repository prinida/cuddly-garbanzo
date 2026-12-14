using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public interface IMatrixFactory
{
    /// <summary>
    /// Создаёт матрицу rows x columns. Должна быть сразу доступна для записи
    /// через matrix[i][j], то есть строки уже созданы нужной длины.
    /// </summary>
    IMatrix Create(int rows, int columns);
}