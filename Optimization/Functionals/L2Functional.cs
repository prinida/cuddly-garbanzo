using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Base;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals;

/// <summary>
/// F(f) = sqrt(sum_i ((r_i)^2)), где r_i = f(x_i) - y_i
/// </summary>
public sealed class L2Functional : PointwiseFunctionalBase, IFunctional, IDifferentiableFunctional, ILeastSquaresFunctional
{
    private readonly IVectorFactory _vectorFactory;
    private readonly IMatrixFactory _matrixFactory;

    public L2Functional(
        IEnumerable<IVector> points,
        IEnumerable<double> targets,
        IVectorFactory vectorFactory,
        IMatrixFactory matrixFactory)
        : base(points, targets)
    {
        _vectorFactory = vectorFactory ?? throw new ArgumentNullException(nameof(vectorFactory));
        _matrixFactory = matrixFactory ?? throw new ArgumentNullException(nameof(matrixFactory));
    }

    public double Value(IFunction function)
    {
        RequireFunction(function);

        var sumOfSquares = 0.0;
        for (int i = 0; i < PointCount; i++)
        {
            var r = ResidualAt(function, i);
            sumOfSquares += r * r;
        }

        return Math.Sqrt(sumOfSquares);
    }

    /// <summary>
    /// sum_i (r * grad f(x_i)) / ||r||.
    /// </summary>
    public IVector Gradient(IFunction function)
    {
        var differentiable = RequireDifferentiable(function);

        var gradient = AccumulateGradient(differentiable, static r => r, out double sumOfSquares);

        var norm = Math.Sqrt(sumOfSquares);
        if (norm > 0)
            for (int j = 0; j < gradient.Length; j++)
                gradient[j] /= norm;

        return ToVector(_vectorFactory, gradient);
    }

    public IVector Residual(IFunction function)
    {
        RequireFunction(function);

        var residual = _vectorFactory.Create(PointCount);
        for (int i = 0; i < PointCount; i++)
            residual.Set(i, ResidualAt(function, i));

        return residual;
    }

    public IMatrix Jacobian(IFunction function)
    {
        var differentiable = RequireDifferentiable(function);

        IMatrix? jacobian = null;
        for (int i = 0; i < PointCount; i++)
        {
            var gradient = differentiable.Gradient(PointAt(i));
            jacobian ??= _matrixFactory.Create(PointCount, gradient.Count);

            if (gradient.Count != jacobian.Columns)
            {
                throw new InvalidOperationException(
                    $"Градиент в точке {i} имеет длину {gradient.Count}, ожидалась {jacobian.Columns}.");
            }

            for (int j = 0; j < gradient.Count; j++)
                jacobian.Set(i, j, gradient.Get(j));
        }

        return jacobian!;
    }
}