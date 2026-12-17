namespace Optimization.Algebra.Interfaces;

public interface IMatrix
{
    int Rows { get; }

    int Columns { get; }

    double Get(int row, int column);

    void Set(int row, int column, double value);

    IVector GetRow(int row);

    IVector GetColumn(int column);

    IMatrix ComputeGramMatrix();

    IMatrix Transpose();

    void SwapRows(int firstRow, int secondRow);

    void SubtractScaledRow(int targetRow, int sourceRow, double factor);
}
