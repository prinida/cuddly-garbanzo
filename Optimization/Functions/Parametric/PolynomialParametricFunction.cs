using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functions.Parametric;

/// <summary>Polynomial with coefficients in ascending order: p[0] + p[1]x + ... .</summary>
public sealed class PolynomialParametricFunction : IParametricFunction
{
    public IFunction Bind(IVector parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        if (parameters.Count == 0)
            throw new ArgumentException("At least one coefficient is required.", nameof(parameters));

        var coefficients = new double[parameters.Count];
        for (var i = 0; i < coefficients.Length; i++)
            coefficients[i] = parameters.Get(i);

        return new BoundPolynomialFunction(coefficients);
    }

    private sealed class BoundPolynomialFunction(double[] coefficients) : IFunction
    {
        public double Value(IVector point)
        {
            ArgumentNullException.ThrowIfNull(point);
            if (point.Count != 1)
                throw new ArgumentException("A polynomial is a function of one variable.", nameof(point));

            var x = point.Get(0);
            var result = coefficients[^1];
            for (var i = coefficients.Length - 2; i >= 0; i--)
                result = result * x + coefficients[i];
            return result;
        }
    }
}
