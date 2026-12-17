using Optimization.Algebra.Base;
using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Factories;

public sealed class VectorFactory : IVectorFactory
{
    public IVector Create(int size) => new Vector(size);
}
