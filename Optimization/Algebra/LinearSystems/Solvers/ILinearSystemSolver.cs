using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.Solvers;

public interface ILinearSystemSolver
{
    IVector Solve(IMatrix matrix, IVector rightPart);
}
