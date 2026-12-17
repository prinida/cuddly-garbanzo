using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Base;

public sealed class Matrix : IMatrix
{
    private readonly double[,] _values;

    public Matrix(int rows, int columns)
    {
        _values = new double[rows, columns];
    }

    public Matrix(double[,] values)
    {
        _values = (double[,])values.Clone();
    }

    public int Rows => _values.GetLength(0);

    public int Columns => _values.GetLength(1);

    public double Get(int row, int column) => _values[row, column];

    public void Set(int row, int column, double value) => _values[row, column] = value;

    public IVector GetRow(int row)
    {
        var result = new Vector(Columns);
        for (int column = 0; column < Columns; column++)
        {
            result.Set(column, Get(row, column));
        }
        return result;
    }

    public IVector GetColumn(int column)
    {
        var result = new Vector(Rows);
        for (int row = 0; row < Rows; row++)
        {
            result.Set(row, Get(row, column));
        }
        return result;
    }

    public IMatrix ComputeGramMatrix()
    {
        var result = new Matrix(Columns, Columns);
        for (int i = 0; i < Columns; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                double sum = 0.0;
                for (int k = 0; k < Rows; k++)
                {
                    sum += Get(k, i) * Get(k, j);
                }
                result.Set(i, j, sum);
            }
        }
        return result;
    }

    public IMatrix Transpose()
    {
        var result = new Matrix(Columns, Rows);
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                result.Set(column, row, Get(row, column));
            }
        }
        return result;
    }

    public void SwapRows(int firstRow, int secondRow)
    {
        for (int column = 0; column < Columns; column++)
        {
            double firstValue = Get(firstRow, column);
            Set(firstRow, column, Get(secondRow, column));
            Set(secondRow, column, firstValue);
        }
    }

    public void SubtractScaledRow(int targetRow, int sourceRow, double factor)
    {
        for (int column = 0; column < Columns; column++)
            Set(targetRow, column, Get(targetRow, column) - factor * Get(sourceRow, column));
    }
}
