using Optimization.Algebra.Interfaces;

namespace Optimization.Algebra.Extensions;

public static class VectorExtensions
{
    public static void CopyInto(this IVector source, IVector destination)
    {
        if (source.Count != destination.Count)
        {
            throw new ArgumentException("Vector sizes must match.");
        }

        for (int i = 0; i < source.Count; i++)
        {
            destination.Set(i, source.Get(i));
        }
    }
}
