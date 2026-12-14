using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.BackSubstitution;

public sealed class BackSubstitutor : IBackSubstitutor
{
    private readonly IVectorFactory _vectorFactory;

    public BackSubstitutor(IVectorFactory vectorFactory) => _vectorFactory = vectorFactory;

    public IVector BackSubstitute(IMatrix augmentedMatrix)
    {
        int size = augmentedMatrix.Columns - 1;
        var solution = _vectorFactory.Create(size);

        for (int row = size - 1; row >= 0; row--)
        {
            var rowValues = augmentedMatrix.GetRow(row);
            double value = rowValues.Get(size);
            for (int column = row + 1; column < size; column++)
            {
                value -= rowValues.Get(column) * solution.Get(column);
            }
            solution.Set(row, value / rowValues.Get(row));
        }

        return solution;
    }
}
