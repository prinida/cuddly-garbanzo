using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functions.Parametric;

/// <summary>f(x) = p[0] + p[1]x[0] + ... + p[n]x[n-1].</summary>
public sealed class LinearParametricFunction : IParametricFunction
{
    public IFunction Bind(IVector parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        if (parameters.Count < 2)
            throw new ArgumentException("A linear function in R^n requires at least two parameters.", nameof(parameters));

        var coefficients = new double[parameters.Count];
        for (var i = 0; i < coefficients.Length; i++)
            coefficients[i] = parameters.Get(i);

        return new BoundLinearFunction(coefficients, parameters.Clone());
    }

    private sealed class BoundLinearFunction(double[] coefficients, IVector parameters)
        : IFunction, IDifferentiableFunction
    {
        public double Value(IVector point)
        {
            ArgumentNullException.ThrowIfNull(point);
            if (point.Count != coefficients.Length - 1)
                throw new ArgumentException("Point dimension must be equal to the linear function dimension.", nameof(point));

            var result = coefficients[0];
            for (var i = 0; i < point.Count; i++)
                result += coefficients[i + 1] * point.Get(i);
            return result;
        }

        public IVector Gradient(IVector point)
        {
            ArgumentNullException.ThrowIfNull(point);
            if (point.Count != coefficients.Length - 1)
                throw new ArgumentException("Point dimension must be equal to the linear function dimension.", nameof(point));

            var gradient = parameters.Clone();
            gradient.Set(0, 1);
            for (var i = 0; i < point.Count; i++)
                gradient.Set(i + 1, point.Get(i));
            return gradient;
        }
    }
}
