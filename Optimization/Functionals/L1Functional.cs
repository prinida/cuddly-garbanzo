using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Base;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals;

/// <summary>
/// F(f) = sum_i |f(x_i) - y_i|.
/// В точках, где остаток равен нулю, берётся субградиент sign(0) = 0.
/// </summary>
public sealed class L1Functional : PointwiseFunctionalBase, IDifferentiableFunctional
{
    private readonly IVectorFactory _vectorFactory;

    public L1Functional(IEnumerable<IVector> points, IEnumerable<double> targets, IVectorFactory vectorFactory)
        : base(points, targets)
    {
        _vectorFactory = vectorFactory ?? throw new ArgumentNullException(nameof(vectorFactory));
    }

    public double Value(IFunction function)
    {
        RequireFunction(function);

        var sum = 0.0;

        for (int i = 0; i < PointCount; i++)
            sum += Math.Abs(ResidualAt(function, i));

        return sum;
    }

    /// <summary>sum_i sign(r_i) * grad f(x_i).</summary>
    public IVector Gradient(IFunction function)
    {
        var differentiable = RequireDifferentiable(function);

        var gradient = AccumulateGradient(differentiable, Sign, out _);
        
        return ToVector(_vectorFactory, gradient);
    }

    private static readonly Func<double, double> Sign = r => r > 0 ? 1 : r < 0 ? -1 : 0;
}