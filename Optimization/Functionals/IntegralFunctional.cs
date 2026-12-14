using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Interfaces;
using Optimization.Functionals.Quadratures;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals;

/// <summary>
/// F(f) = ∫_Ω f(x) dx по n-мерному параллелепипеду Ω = [a_1, b_1] x ... x [a_n, b_n].
/// Интеграл считается тензорным произведением одномерных квадратур, сетка узлов и
/// весов строится один раз в конструкторе, поэтому Value детерминирован.
/// <para>
/// Размерность области (длина lower/upper) должна совпадать с размерностью точек,
/// которые принимает f: проверить это через IFunction нельзя.
/// </para>
/// <para>
/// В Value точка передаётся в f одним и тем же объектом, координаты которого
/// перезаписываются на каждом узле. f не должна сохранять ссылку на неё.
/// </para>
/// </summary>
public sealed class IntegralFunctional : IFunctional
{
    private const long DefaultMaxPoints = 2_000_000;

    private readonly IVectorFactory _vectorFactory;
    private readonly double[][] _nodes;
    private readonly double[][] _weights;

    public IntegralFunctional(
        IVector lower,
        IVector upper,
        IVectorFactory vectorFactory,
        int nodesPerPart = 5,
        int parts = 10,
        long maxPoints = DefaultMaxPoints)
        : this(lower, upper, vectorFactory, new GaussLegendreQuadrature(nodesPerPart, parts), maxPoints)
    {
    }

    public IntegralFunctional(
        IVector lower,
        IVector upper,
        IVectorFactory vectorFactory,
        IQuadrature quadrature,
        long maxPoints = DefaultMaxPoints)
    {
        ArgumentNullException.ThrowIfNull(lower);
        ArgumentNullException.ThrowIfNull(upper);
        ArgumentNullException.ThrowIfNull(quadrature);
        
        _vectorFactory = vectorFactory ?? throw new ArgumentNullException(nameof(vectorFactory));

        if (lower.Count == 0)
        {
            throw new ArgumentException("Область должна иметь хотя бы одно измерение.", nameof(lower));
        }

        if (lower.Count != upper.Count)
        {
            throw new ArgumentException(
                $"Длины границ не совпадают: {lower.Count} и {upper.Count}.", nameof(upper));
        }

        var n = lower.Count;
        _nodes = new double[n][];
        _weights = new double[n][];

        var total = 1L;
        for (int i = 0; i < n; i++)
        {
            var a = lower[i];
            var b = upper[i];
            
            if (!double.IsFinite(a) || !double.IsFinite(b) || !(a < b))
            {
                throw new ArgumentException(
                    $"Ось {i}: ожидалось конечное lower < upper, получено [{a}, {b}].");
            }

            var rule = quadrature.Build(a, b);
            _nodes[i] = rule.Nodes;
            _weights[i] = rule.Weights;

            try
            {
                total = checked(total * rule.Nodes.Length);
            }
            catch (OverflowException)
            {
                total = long.MaxValue;
            }

            if (total > maxPoints)
            {
                throw new ArgumentException(
                    $"Слишком много узлов сетки (больше {maxPoints}). Уменьшите число узлов, число частей или размерность.");
            }
        }

        Dimension = n;
        PointCount = total;
    }

    /// <summary>Размерность области интегрирования.</summary>
    public int Dimension { get; }

    /// <summary>Сколько раз Value вызывает f.</summary>
    public long PointCount { get; }

    public double Value(IFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);

        var n = Dimension;
        var point = _vectorFactory.Create(n);
        var index = new int[n];
        var prefix = new double[n + 1]; // prefix[i] = произведение весов по осям 0..i-1
        prefix[0] = 1;

        for (int i = 0; i < n; i++)
        {
            point[i] = _nodes[i][0];
            prefix[i + 1] = prefix[i] * _weights[i][0];
        }

        var sum = 0.0;
        while (true)
        {
            sum += prefix[n] * function.Value(point);

            // счётчик по осям, последняя ось меняется быстрее всех
            var axis = n - 1;
            while (axis >= 0 && ++index[axis] == _nodes[axis].Length)
            {
                index[axis] = 0;
                axis--;
            }

            if (axis < 0)
            {
                break;
            }

            for (int i = axis; i < n; i++)
            {
                point[i] = _nodes[i][index[i]];
                prefix[i + 1] = prefix[i] * _weights[i][index[i]];
            }
        }

        return sum;
    }
}