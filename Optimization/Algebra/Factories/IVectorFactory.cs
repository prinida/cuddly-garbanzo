using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public interface IVectorFactory
{
    /// <summary>Создаёт вектор заданной длины.</summary>
    IVector Create(int size);
}