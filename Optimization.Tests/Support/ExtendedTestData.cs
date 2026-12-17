using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;
using static Optimization.Tests.Support.OptimizerTestKit;

namespace Optimization.Tests.Support;

internal static class ExtendedTestData
{
    public static IVector[] Points(params double[][] coordinates)
        => coordinates.Select(Vector).ToArray();

    public static IVector[] Points1D(params double[] coordinates)
        => coordinates.Select(coordinate => Vector(coordinate)).ToArray();

    public static (IVector[] Points, double[] Targets) CreateSamples(
        IParametricFunction parametric,
        IVector trueParameters,
        IVector[] points)
    {
        var bound = parametric.Bind(trueParameters);
        var targets = new double[points.Length];
        for (var i = 0; i < points.Length; i++)
        {
            targets[i] = bound.Value(points[i]);
        }
        return (points, targets);
    }
}
