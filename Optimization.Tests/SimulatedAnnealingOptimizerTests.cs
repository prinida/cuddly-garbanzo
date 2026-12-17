using Optimization.Functionals;
using Optimization.Functions.Parametric;
using Optimization.Tests.Support;
using Xunit;
using static Optimization.Tests.Support.OptimizerTestKit;

namespace Optimization.Tests;

public sealed class SimulatedAnnealingOptimizerTests
{
    /// <summary>
    /// Проверяет универсальный SimulatedAnnealingOptimizer с недифференцируемым
    /// LInfFunctional и LinearParametricFunction. На точках 0 и 1 заданы значения 1 и 3,
    /// поэтому целевые параметры равны [1, 2]. Поиск идёт из [0, 0] в симметричном боксе
    /// [-4, 4]^2; оптимизатор должен найти параметры с точностью 1e-4 и не выйти за границы.
    /// </summary>
    [Fact]
    public void Minimize_LInfWithLinearFunction_FindsBoundedSolution()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 1);
        var (minimum, maximum) = CreateSymmetricBounds(1, 2);
        var functional = new LInfFunctional(points, targets);
        var parametric = new LinearParametricFunction();

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional,
            parametric,
            Vector(0, 0),
            minimum,
            maximum);

        TestAssert.VectorsClose(Vector(1, 2), result, SimulatedAnnealingTolerance);
        Assert.InRange(result.Get(0), minimum.Get(0), maximum.Get(0));
        Assert.InRange(result.Get(1), minimum.Get(1), maximum.Get(1));
    }

    /// <summary>
    /// Проверяет универсальный SimulatedAnnealingOptimizer на паре, где и функция,
    /// и функционал не дифференцируемы: L1Functional + PolynomialParametricFunction степени 1.
    /// На точках 0, 1, 2, 3 заданы значения y = 1 + 2x. Из начальных коэффициентов [0, 0]
    /// в боксе [-4, 4]^2 должны быть найдены коэффициенты [1, 2] с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L1WithPolynomialFunction_FindsCoefficients()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 1, 2, 3);
        var (minimum, maximum) = CreateSymmetricBounds(1, 2);
        var functional = new L1Functional(points, targets, VectorFactory);
        var parametric = new PolynomialParametricFunction();

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional,
            parametric,
            Vector(0, 0),
            minimum,
            maximum);

        TestAssert.VectorsClose(Vector(1, 2), result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет связку SimulatedAnnealingOptimizer + IntegralFunctional +
    /// PolynomialParametricFunction степени 2. Интеграл полинома p0 + p1*x + p2*x^2
    /// на [0, 1] равен p0 + p1/2 + p2/3 и вычисляется тензорной квадратурой Гаусса-Лежандра.
    /// В кубе [-1, 1]^3 минимум достигается в углу [-1, -1, -1]; из начальной точки [0, 0, 0]
    /// оптимизатор должен найти его с точностью 1e-4 и не выйти за границы области.
    /// </summary>
    [Fact]
    public void Minimize_IntegralWithPolynomialFunction_FindsBoundaryMinimum()
    {
        var minimum = Vector(-1, -1, -1);
        var maximum = Vector(1, 1, 1);
        var functional = new IntegralFunctional(Vector(0), Vector(1), VectorFactory);
        var parametric = new PolynomialParametricFunction();

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional,
            parametric,
            Vector(0, 0, 0),
            minimum,
            maximum);

        TestAssert.VectorsClose(Vector(-1, -1, -1), result, SimulatedAnnealingTolerance);
        Assert.InRange(result.Get(0), minimum.Get(0), maximum.Get(0));
        Assert.InRange(result.Get(1), minimum.Get(1), maximum.Get(1));
        Assert.InRange(result.Get(2), minimum.Get(2), maximum.Get(2));
    }

    /// <summary>
    /// Проверяет связку SimulatedAnnealingOptimizer + L2Functional +
    /// NaturalCubicSplineParametricFunction с узлами 0, 1, 2. В узлах заданы значения
    /// y = 1 + x, то есть [1, 2, 3]; параметры Bind — значения сплайна в узлах.
    /// Из начальных [0, 0, 0] в боксе [-6, 6]^3 оптимизатор должен найти [1, 2, 3]
    /// с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L2WithSplineFunction_FindsKnotValues()
    {
        var (points, targets) = CreateLineSamples(1, 1, 0, 1, 2);
        var (minimum, maximum) = CreateSymmetricBounds(1, 2, 3);
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new NaturalCubicSplineParametricFunction([0, 1, 2]);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional,
            parametric,
            Vector(0, 0, 0),
            minimum,
            maximum);

        TestAssert.VectorsClose(Vector(1, 2, 3), result, SimulatedAnnealingTolerance);
    }


    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + L1Functional + PiecewiseLinearParametricFunction
    /// с неравномерными узлами [0, 1, 2.5, 4] и целевыми значениями [2, -1, 3, 0.5].
    /// Данные задаются в узлах и промежуточных точках; из нулевого вектора в боксе [-6, 6]^4
    /// должны быть найдены значения в узлах с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L1WithNonUniformPiecewiseLinearFunction_FindsKnotValues()
    {
        var trueParameters = Vector(2.0, -1.0, 3.0, 0.5);
        var (minimum, maximum) = CreateSymmetricBounds(2.0, -1.0, 3.0, 0.5);
        var parametric = new PiecewiseLinearParametricFunction([0, 1, 2.5, 4]);
        var points = ExtendedTestData.Points1D(0, 0.5, 1, 1.75, 2.5, 3.25, 4);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L1Functional(samplePoints, targets, VectorFactory);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + L2Functional + PolynomialParametricFunction
    /// степени 2 с коэффициентами [0.5, -1, 2]. Значения полинома задаются в точках
    /// -2, -1, 0, 1, 2; из нулевых коэффициентов в боксе [-4, 4]^3 должны быть найдены
    /// исходные коэффициенты с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L2WithQuadraticPolynomialFunction_FindsCoefficients()
    {
        var trueParameters = Vector(0.5, -1.0, 2.0);
        var (minimum, maximum) = CreateSymmetricBounds(0.5, -1.0, 2.0);
        var parametric = new PolynomialParametricFunction();
        var points = ExtendedTestData.Points1D(-2, -1, 0, 1, 2);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + L2Functional + PolynomialParametricFunction
    /// степени 3 с коэффициентами [0.25, -1.5, 2, -0.75]. Данные задаются в пяти точках;
    /// поиск идёт из нулевого вектора в боксе [-4, 4]^4, ожидается восстановление
    /// коэффициентов с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L2WithCubicPolynomialFunction_FindsCoefficients()
    {
        var trueParameters = Vector(0.25, -1.5, 2.0, -0.75);
        var (minimum, maximum) = CreateSymmetricBounds(0.25, -1.5, 2.0, -0.75);
        var parametric = new PolynomialParametricFunction();
        var points = ExtendedTestData.Points1D(-2, -1, 0, 1, 2);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + LInfFunctional + NaturalCubicSplineParametricFunction
    /// с узлами [0, 1, 2, 3] и значениями [1, -1, 2, 0]. Целевые значения берутся в точках
    /// 0.25, 0.75, 1.5, 2.5, не совпадающих с узлами; из нулевого вектора в боксе [-4, 4]^4
    /// должны быть найдены значения в узлах с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_LInfWithSplineFunction_FindsKnotValues()
    {
        var trueParameters = Vector(1.0, -1.0, 2.0, 0.0);
        var (minimum, maximum) = CreateSymmetricBounds(1.0, -1.0, 2.0, 0.0);
        var parametric = new NaturalCubicSplineParametricFunction([0, 1, 2, 3]);
        var points = ExtendedTestData.Points1D(0.25, 0.75, 1.5, 2.5);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new LInfFunctional(samplePoints, targets);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + IntegralFunctional + двумерную
    /// LinearParametricFunction с тремя параметрами. Интеграл по прямоугольнику
    /// [0, 2] x [0, 3] вычисляется квадратурой Гаусса-Лежандра с двумя узлами на часть
    /// (точно для линейной функции). В кубе [-1, 1]^3 минимум достигается в углу
    /// [-1, -1, -1]; из [0, 0, 0] оптимизатор должен прийти туда с точностью 1e-4,
    /// не выходя за границы.
    /// </summary>
    [Fact]
    public void Minimize_IntegralWithTwoDimensionalLinearFunction_FindsBoundaryMinimum()
    {
        var minimum = Vector(-1, -1, -1);
        var maximum = Vector(1, 1, 1);
        var functional = new IntegralFunctional(
            Vector(0, 0),
            Vector(2, 3),
            VectorFactory,
            nodesPerPart: 2,
            parts: 1);
        var parametric = new LinearParametricFunction();

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(Vector(-1, -1, -1), result, SimulatedAnnealingTolerance);
        Assert.InRange(result.Get(0), minimum.Get(0), maximum.Get(0));
        Assert.InRange(result.Get(1), minimum.Get(1), maximum.Get(1));
        Assert.InRange(result.Get(2), minimum.Get(2), maximum.Get(2));
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + L1Functional + многомерную
    /// LinearParametricFunction в R^2 с коэффициентами [0.75, -1.5, 2.25]. Данные
    /// задаются в семи точках плоскости; из нулевого вектора в боксе [-4.5, 4.5]^3
    /// должны быть найдены исходные коэффициенты с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_L1WithTwoDimensionalLinearFunction_FindsPlaneCoefficients()
    {
        var trueParameters = Vector(0.75, -1.5, 2.25);
        var (minimum, maximum) = CreateSymmetricBounds(0.75, -1.5, 2.25);
        var parametric = new LinearParametricFunction();
        var points = ExtendedTestData.Points(
            [0, 0], [1, 0], [0, 1], [1, 1], [2, -1], [-1, 2], [3, 2]);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L1Functional(samplePoints, targets, VectorFactory);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + IntegralFunctional + PiecewiseLinearParametricFunction
    /// с узлами [0, 1, 2] на отрезке [0, 2]. Квадратура разбита на две части, поэтому излом
    /// в x = 1 не нарушает точность; интеграл равен 0.5*p0 + p1 + 0.5*p2. В кубе [-1, 1]^3
    /// минимум достигается в [-1, -1, -1] со значением -2; из нулевой точки оптимизатор должен
    /// найти его с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_IntegralWithPiecewiseLinearFunction_FindsBoundaryMinimum()
    {
        var minimum = Vector(-1, -1, -1);
        var maximum = Vector(1, 1, 1);
        var functional = new IntegralFunctional(
            Vector(0),
            Vector(2),
            VectorFactory,
            nodesPerPart: 2,
            parts: 2);
        var parametric = new PiecewiseLinearParametricFunction([0, 1, 2]);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(minimum, result, SimulatedAnnealingTolerance);
        TestAssert.Close(-2, functional.Value(parametric.Bind(result)), SimulatedAnnealingTolerance);
        Assert.InRange(result.Get(0), minimum.Get(0), maximum.Get(0));
        Assert.InRange(result.Get(1), minimum.Get(1), maximum.Get(1));
        Assert.InRange(result.Get(2), minimum.Get(2), maximum.Get(2));
    }

    /// <summary>
    /// Проверяет знак весов квадратуры на отрицательном отрезке: IntegralFunctional
    /// интегрирует LinearParametricFunction p0 + p1*x по [-3, -1] квадратурой
    /// Гаусса-Лежандра с двумя узлами. Интеграл равен 2*p0 - 4*p1, поэтому в боксе
    /// [-1, 1]^2 минимум достигается в [-1, 1] и равен -6; из [0, 0] оптимизатор
    /// должен прийти в эту точку с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_IntegralWithLinearFunctionOnNegativeInterval_FindsSignedBoundaryMinimum()
    {
        var minimum = Vector(-1, -1);
        var maximum = Vector(1, 1);
        var functional = new IntegralFunctional(
            Vector(-3),
            Vector(-1),
            VectorFactory,
            nodesPerPart: 2,
            parts: 1);
        var parametric = new LinearParametricFunction();

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0), minimum, maximum);

        TestAssert.VectorsClose(Vector(-1, 1), result, SimulatedAnnealingTolerance);
        TestAssert.Close(-6, functional.Value(parametric.Bind(result)), SimulatedAnnealingTolerance);
        Assert.InRange(result.Get(0), minimum.Get(0), maximum.Get(0));
        Assert.InRange(result.Get(1), minimum.Get(1), maximum.Get(1));
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + LInfFunctional + PolynomialParametricFunction
    /// степени 2 с коэффициентами [0.5, -1, 2]. Значения полинома заданы в точках -2..2;
    /// минимаксная норма равна нулю в исходных коэффициентах; из [0, 0, 0] в боксе [-4, 4]^3
    /// должны быть найдены [0.5, -1, 2] с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_LInfWithQuadraticPolynomialFunction_FindsCoefficients()
    {
        var trueParameters = Vector(0.5, -1.0, 2.0);
        var (minimum, maximum) = CreateSymmetricBounds(0.5, -1.0, 2.0);
        var parametric = new PolynomialParametricFunction();
        var points = ExtendedTestData.Points1D(-2, -1, 0, 1, 2);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new LInfFunctional(samplePoints, targets);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }

    /// <summary>
    /// Проверяет SimulatedAnnealingOptimizer + LInfFunctional +
    /// PiecewiseLinearParametricFunction с неравномерными узлами [0, 1, 2.5, 4]
    /// и значениями [2, -1, 3, 0.5]. Данные берутся в узлах и между ними; из нулевого
    /// вектора в боксе [-6, 6]^4 должны быть найдены значения в узлах с точностью 1e-4.
    /// </summary>
    [Fact]
    public void Minimize_LInfWithNonUniformPiecewiseLinearFunction_FindsKnotValues()
    {
        var trueParameters = Vector(2.0, -1.0, 3.0, 0.5);
        var (minimum, maximum) = CreateSymmetricBounds(2.0, -1.0, 3.0, 0.5);
        var parametric = new PiecewiseLinearParametricFunction([0, 1, 2.5, 4]);
        var points = ExtendedTestData.Points1D(0, 0.5, 1, 1.75, 2.5, 3.25, 4);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new LInfFunctional(samplePoints, targets);

        var result = CreateSimulatedAnnealing(minimum, maximum).Minimize(
            functional, parametric, Vector(0, 0, 0, 0), minimum, maximum);

        TestAssert.VectorsClose(trueParameters, result, SimulatedAnnealingTolerance);
    }
}
