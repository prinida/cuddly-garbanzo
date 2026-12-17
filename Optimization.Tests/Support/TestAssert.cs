using Optimization.Algebra.Interfaces;
using Xunit.Sdk;

namespace Optimization.Tests.Support;

internal static class TestAssert
{
    public static void Close(double expected, double actual, double tolerance, string? message = null)
    {
        if (double.IsNaN(actual) || double.IsInfinity(actual) || Math.Abs(expected - actual) > tolerance)
        {
            throw new XunitException(
                $"{message ?? "Values differ"}: expected {expected}, actual {actual}, tolerance {tolerance}.");
        }
    }

    public static void VectorsClose(IVector expected, IVector actual, double tolerance)
    {
        if (expected.Count != actual.Count)
            throw new XunitException($"Vector lengths differ: expected {expected.Count}, actual {actual.Count}.");

        for (var i = 0; i < expected.Count; i++)
        {
            if (Math.Abs(expected.Get(i) - actual.Get(i)) > tolerance)
            {
                throw new XunitException(
                    $"Component {i} differs: expected [{string.Join(", ", ToArray(expected))}], " +
                    $"actual [{string.Join(", ", ToArray(actual))}], tolerance {tolerance}.");
            }
        }
    }

    private static double[] ToArray(IVector vector)
    {
        var values = new double[vector.Count];
        for (var i = 0; i < vector.Count; i++)
        {
            values[i] = vector.Get(i);
        }
        return values;
    }
}
