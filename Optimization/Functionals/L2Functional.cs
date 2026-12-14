using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Base;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals;

/// <summary>
/// F(f) = sqrt(sum_i (f(x_i) - y_i)^2).
/// <para>
/// Value(f) = ||r||, где r = Residual(f) — вектор остатков f(x_i) - y_i.
/// Residual и Jacobian задают r и его якобиан J как есть (корень применяется
/// только к сумме квадратов в Value и Gradient). Поэтому метод Гаусса-Ньютона,
/// который минимизирует ||r||^2, находит тот же минимум, но значения Value и
/// ||r||^2 различаются: Value(f)^2 == ||Residual(f)||^2.
/// </para>
/// <para>
/// Gradient = J^T r / ||r||. При ||r|| = 0 (точный минимум) возвращается нулевой вектор.
/// </para>
/// </summary>
public sealed class L2Functional : PointwiseFunctionalBase, IDifferentiableFunctional, ILeastSquaresFunctional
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

    /// <summary>r_i = f(x_i) - y_i. Для вызова нужен только IFunction.</summary>
    public IVector Residual(IFunction function)
    {
        RequireFunction(function);

        IVector residual = _vectorFactory.Create(PointCount);
        for (int i = 0; i < PointCount; i++)
        {
            residual[i] = ResidualAt(function, i);
        }

        return residual;
    }

    /// <summary>J[i][j] = d f(x_i) / d p_j, то есть строка i равна Gradient(x_i).</summary>
    public IMatrix Jacobian(IFunction function)
    {
        var differentiable = RequireDifferentiable(function);

        IMatrix? jacobian = null;
        for (int i = 0; i < PointCount; i++)
        {
            var gradient = differentiable.Gradient(PointAt(i));
            jacobian ??= _matrixFactory.Create(PointCount, gradient.Count);

            if (gradient.Count != jacobian[i].Count)
            {
                throw new InvalidOperationException(
                    $"Градиент в точке {i} имеет длину {gradient.Count}, ожидалась {jacobian[i].Count}.");
            }

            var row = jacobian[i];

            for (int j = 0; j < gradient.Count; j++)
            {
                row[j] = gradient[j];
            }
        }

        return jacobian!;
    }
}