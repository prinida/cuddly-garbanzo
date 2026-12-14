using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public interface IVectorFactory
{
    IVector Create(int size);
}
