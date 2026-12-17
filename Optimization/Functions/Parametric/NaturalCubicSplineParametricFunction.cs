using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functions.Parametric;

/// <summary>Natural cubic spline interpolation. Knots are fixed; Bind parameters are values at the knots.</summary>
public sealed class NaturalCubicSplineParametricFunction : IParametricFunction
{
    private readonly double[] _knots;

    public NaturalCubicSplineParametricFunction(IEnumerable<double> knots)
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

        return new BoundNaturalCubicSpline(_knots, values);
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

    private sealed class BoundNaturalCubicSpline : IFunction, IDifferentiableFunction
    {
        private readonly double[] _knots;
        private readonly double[] _a;
        private readonly double[] _b;
        private readonly double[] _c;
        private readonly double[] _d;

        public BoundNaturalCubicSpline(double[] knots, double[] values)
        {
            _knots = knots;
            var count = knots.Length;
            _a = values;
            _b = new double[count - 1];
            _c = new double[count];
            _d = new double[count - 1];

            if (count == 2)
            {
                _b[0] = (values[1] - values[0]) / (knots[1] - knots[0]);
                return;
            }

            var h = new double[count - 1];
            for (var i = 0; i < h.Length; i++) h[i] = knots[i + 1] - knots[i];

            var lower = new double[count - 2];
            var diagonal = new double[count - 2];
            var upper = new double[count - 2];
            var rhs = new double[count - 2];
            for (var i = 1; i < count - 1; i++)
            {
                var row = i - 1;
                lower[row] = h[i - 1];
                diagonal[row] = 2 * (h[i - 1] + h[i]);
                upper[row] = h[i];
                rhs[row] = 6 * ((values[i + 1] - values[i]) / h[i]
                              - (values[i] - values[i - 1]) / h[i - 1]);
            }

            for (var i = 1; i < diagonal.Length; i++)
            {
                var factor = lower[i] / diagonal[i - 1];
                diagonal[i] -= factor * upper[i - 1];
                rhs[i] -= factor * rhs[i - 1];
            }
            _c[count - 2] = rhs[^1] / diagonal[^1];
            for (var i = diagonal.Length - 2; i >= 0; i--)
                _c[i + 1] = (rhs[i] - upper[i] * _c[i + 2]) / diagonal[i];
            _c[0] = 0;
            _c[^1] = 0;

            for (var i = 0; i < count - 1; i++)
            {
                _b[i] = (values[i + 1] - values[i]) / h[i]
                        - h[i] * (2 * _c[i] + _c[i + 1]) / 6;
                _d[i] = (_c[i + 1] - _c[i]) / (6 * h[i]);
            }
        }

        public double Value(IVector point)
        {
            var (i, dx) = Locate(point);
            return _a[i] + dx * (_b[i] + dx * (_c[i] * 0.5 + dx * _d[i]));
        }

        public IVector Gradient(IVector point)
        {
            var (i, dx) = Locate(point);
            var derivative = _b[i] + dx * (_c[i] + 3 * _d[i] * dx);
            var gradient = point.Clone();
            gradient.Set(0, derivative);
            return gradient;
        }

        private (int segment, double dx) Locate(IVector point)
        {
            ArgumentNullException.ThrowIfNull(point);
            if (point.Count != 1)
                throw new ArgumentException("A cubic spline is a function of one variable.", nameof(point));

            var x = point.Get(0);
            var i = FindSegment(x);
            return (i, x - _knots[i]);
        }

        private int FindSegment(double x)
        {
            if (x <= _knots[0]) return 0;
            if (x >= _knots[^1]) return _knots.Length - 2;
            var index = Array.BinarySearch(_knots, x);
            return index >= 0 ? Math.Min(index, _knots.Length - 2) : ~index - 1;
        }
    }
}
