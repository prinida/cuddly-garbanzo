using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.LinearSystems.BackSubstitution;

public interface IBackSubstitutor
{
    IVector BackSubstitute(IMatrix matrix);
}
