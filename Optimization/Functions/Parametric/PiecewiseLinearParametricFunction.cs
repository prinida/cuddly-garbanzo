using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functions.Parametric;

/// <summary>Piecewise-linear interpolation. Knots are fixed; Bind parameters are values at the knots.</summary>
public sealed class PiecewiseLinearParametricFunction : IParametricFunction
{
    private readonly double[] _knots;

    public PiecewiseLinearParametricFunction(IEnumerable<double> knots)
    {
        ArgumentNullException.ThrowIfNull(knots);
        _knots = [.. knots];
        ValidateKnots(_knots);
    }

    public IFunction Bind(IVector parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        if (parameters.Count != _knots.Length)
            throw new ArgumentException("The number of parameters must equal the number of knots.", nameof(parameters));

        var values = new double[parameters.Count];
        for (var i = 0; i < values.Length; i++)
            values[i] = parameters.Get(i);

        return new BoundPiecewiseLinearFunction(_knots, values, parameters.Clone());
    }

    private static void ValidateKnots(double[] knots)
    {
        if (knots.Length < 2)
            throw new ArgumentException("At least two knots are required.", nameof(knots));
        if (!double.IsFinite(knots[0]))
            throw new ArgumentException("Knots must be finite.", nameof(knots));
        for (var i = 1; i < knots.Length; i++)
            if (!double.IsFinite(knots[i]) || knots[i] <= knots[i - 1])
                throw new ArgumentException("Knots must be finite and strictly increasing.", nameof(knots));
    }

    private sealed class BoundPiecewiseLinearFunction(double[] knots, double[] values, IVector parameters)
        : IFunction, IDifferentiableFunction
    {
        public double Value(IVector point)
        {
            var x = GetArgument(point);
            var i = FindSegment(x);
            var t = (x - knots[i]) / (knots[i + 1] - knots[i]);
            return values[i] + t * (values[i + 1] - values[i]);
        }

        public IVector Gradient(IVector point)
        {
            var x = GetArgument(point);
            var i = FindSegment(x);
            var t = (x - knots[i]) / (knots[i + 1] - knots[i]);
            var gradient = parameters.Clone();
            for (var j = 0; j < gradient.Count; j++)
                gradient.Set(j, 0);
            gradient.Set(i, 1 - t);
            gradient.Set(i + 1, t);
            return gradient;
        }

        private static double GetArgument(IVector point)
        {
            ArgumentNullException.ThrowIfNull(point);
            if (point.Count != 1)
                throw new ArgumentException("A piecewise-linear function is a function of one variable.", nameof(point));
            return point.Get(0);
        }

        private int FindSegment(double x)
        {
            if (x <= knots[0]) return 0;
            if (x >= knots[^1]) return knots.Length - 2;
            var index = Array.BinarySearch(knots, x);
            return index >= 0 ? Math.Min(index, knots.Length - 2) : ~index - 1;
        }
    }
}
