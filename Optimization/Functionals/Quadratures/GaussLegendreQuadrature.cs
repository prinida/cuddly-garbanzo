namespace Optimization.Functionals.Quadratures;

/// <summary>
/// Составная квадратура Гаусса-Лежандра: отрезок делится на <c>parts</c> равных частей,
/// на каждой применяется формула Гаусса с <c>nodesPerPart</c> узлами
/// (точна для многочленов степени до 2*nodesPerPart - 1 на каждой части).
/// Узлы и веса на [-1, 1] считаются один раз в конструкторе.
/// </summary>
public sealed class GaussLegendreQuadrature : IQuadrature
{
    private readonly double[] _baseNodes;
    private readonly double[] _baseWeights;
    private readonly int _parts;

    public GaussLegendreQuadrature(int nodesPerPart = 5, int parts = 10)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(nodesPerPart, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(parts, 1);

        _parts = parts;
        (_baseNodes, _baseWeights) = ComputeLegendreRule(nodesPerPart);
    }

    public int NodesPerPart => _baseNodes.Length;

    public int Parts => _parts;

    public QuadratureRule Build(double a, double b)
    {
        if (!(a < b) || !double.IsFinite(a) || !double.IsFinite(b))
        {
            throw new ArgumentException($"Некорректный отрезок [{a}, {b}].");
        }

        var k = _baseNodes.Length;
        var nodes = new double[k * _parts];
        var weights = new double[k * _parts];

        var partWidth = (b - a) / _parts;
        var half = partWidth / 2;

        for (int p = 0; p < _parts; p++)
        {
            var center = a + partWidth * (p + 0.5);
            for (int j = 0; j < k; j++)
            {
                nodes[p * k + j] = center + half * _baseNodes[j];
                weights[p * k + j] = half * _baseWeights[j];
            }
        }

        return new QuadratureRule(nodes, weights);
    }

    /// <summary>Корни многочлена Лежандра P_n (метод Ньютона) и веса Гаусса на [-1, 1].</summary>
    private static (double[] Nodes, double[] Weights) ComputeLegendreRule(int n)
    {
        var nodes = new double[n];
        var weights = new double[n];

        for (int i = 0; i < (n + 1) / 2; i++)
        {
            var z = Math.Cos(Math.PI * (i + 0.75) / (n + 0.5));
            var derivative = 0.0;

            for (int iteration = 0; iteration < 100; iteration++)
            {
                var p1 = 1.0;
                var p2 = 0.0;
                for (int j = 1; j <= n; j++)
                {
                    var p3 = p2;
                    p2 = p1;
                    p1 = ((2 * j - 1) * z * p2 - (j - 1) * p3) / j;
                }

                derivative = n * (z * p1 - p2) / (z * z - 1);
                var step = p1 / derivative;
                z -= step;

                if (Math.Abs(step) < 1e-15)
                {
                    break;
                }
            }

            // производная в уточнённой точке (шаг уже порядка 1e-15, но пересчитаем для точности весов)
            {
                var p1 = 1.0;
                var p2 = 0.0;
                
                for (int j = 1; j <= n; j++)
                {
                    double p3 = p2;
                    p2 = p1;
                    p1 = ((2 * j - 1) * z * p2 - (j - 1) * p3) / j;
                }

                derivative = n * (z * p1 - p2) / (z * z - 1);
            }

            nodes[i] = -z;
            nodes[n - 1 - i] = z;
            weights[i] = weights[n - 1 - i] = 2 / ((1 - z * z) * derivative * derivative);
        }

        return (nodes, weights);
    }
}