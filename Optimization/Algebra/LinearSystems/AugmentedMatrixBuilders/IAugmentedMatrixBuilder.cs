using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.AugmentedMatrixBuilders;

public interface IAugmentedMatrixBuilder
{
    IMatrix Build(IMatrix matrix, IVector rightPart);
}
