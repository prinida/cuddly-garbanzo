using Optimization.Algebra.Factories;
using Optimization.Algebra.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals.Base;

/// <summary>
/// Общая часть функционалов вида «норма разности f(x_i) - y_i по набору точек».
/// Объект неизменяемый: точки и целевые значения копируются в конструкторе.
/// </summary>
public abstract class PointwiseFunctionalBase
{
    private readonly IVector[] _points;
    private readonly double[] _targets;

    protected PointwiseFunctionalBase(IEnumerable<IVector> points, IEnumerable<double> targets)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(targets);

        _points = [.. points.Select(p => (p ?? throw new ArgumentException("Точка не может быть null.", nameof(points))).Clone())];
        _targets = [.. targets];

        if (_points.Length == 0)
        {
            throw new ArgumentException("Набор точек не может быть пустым.", nameof(points));
        }

        if (_points.Length != _targets.Length)
        {
            throw new ArgumentException(
                $"Число точек ({_points.Length}) не совпадает с числом значений ({_targets.Length}).",
                nameof(targets));
        }

        var dimension = _points[0].Count;
        for (int i = 0; i < _points.Length; i++)
        {
            if (_points[i].Count != dimension)
            {
                throw new ArgumentException(
                    $"Точка {i} имеет размерность {_points[i].Count}, ожидалась {dimension}.", nameof(points));
            }

            if (!double.IsFinite(_targets[i]))
            {
                throw new ArgumentException($"Целевое значение {i} не является конечным числом.", nameof(targets));
            }
        }
    }

    /// <summary>Число точек.</summary>
    public int PointCount => _points.Length;

    /// <summary>Размерность пространства, в котором лежат точки.</summary>
    public int PointDimension => _points[0].Count;

    protected IVector PointAt(int index) => _points[index];

    /// <summary>Остаток r_i = f(x_i) - y_i.</summary>
    protected double ResidualAt(IFunction function, int index) =>
        function.Value(_points[index]) - _targets[index];

    protected static IFunction RequireFunction(IFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return function;
    }

    protected static IDifferentiableFunction RequireDifferentiable(IFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);

        return function as IDifferentiableFunction
            ?? throw new ArgumentException(
                $"Функция типа {function.GetType().Name} не реализует IDifferentiableFunction, " +
                "градиент по параметрам вычислить нельзя.",
                nameof(function));
    }

    /// <summary>
    /// Считает S = sum_i coefficient(r_i) * grad f(x_i) за один проход по точкам.
    /// Заодно возвращает sum r_i^2, чтобы не вызывать f второй раз.
    /// </summary>
    protected double[] AccumulateGradient(
        IDifferentiableFunction function,
        Func<double, double> coefficient,
        out double sumOfSquares)
    {
        double[]? accumulator = null;
        sumOfSquares = 0;

        for (int i = 0; i < _points.Length; i++)
        {
            var residual = ResidualAt(function, i);
            sumOfSquares += residual * residual;

            var gradient = function.Gradient(_points[i]);
            accumulator ??= new double[gradient.Count];

            if (gradient.Count != accumulator.Length)
            {
                throw new InvalidOperationException(
                    $"Градиент в точке {i} имеет длину {gradient.Count}, ожидалась {accumulator.Length}.");
            }

            var c = coefficient(residual);
            if (c == 0)
                continue;

            for (int j = 0; j < accumulator.Length; j++)
                accumulator[j] += c * gradient.Get(j);
        }

        return accumulator!; // точек минимум одна, проверено в конструкторе
    }

    protected static IVector ToVector(IVectorFactory factory, double[] values)
    {
        var vector = factory.Create(values.Length);
        
        for (int i = 0; i < values.Length; i++)
            vector.Set(i, values[i]);

        return vector;
    }
}