using Optimization.Functionals;
using Optimization.Functions.Parametric;
using Optimization.Tests.Support;
using Xunit;
using static Optimization.Tests.Support.OptimizerTestKit;

namespace Optimization.Tests;

public sealed class GaussNewtonOptimizerTests
{
    /// <summary>
    /// Проверяет связку GaussNewtonOptimizer + L2Functional + LinearParametricFunction.
    /// На точках x = -1, 0, 1, 2 передаются значения y = 1 + 2x.
    /// Из начальных параметров [0, 0] оптимизатор должен восстановить параметры [1, 2] с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithLinearFunction_RecoversParameters()
    {
        var (points, targets) = CreateLineSamples(1, 2, -1, 0, 1, 2);
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new LinearParametricFunction();

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0));

        TestAssert.VectorsClose(Vector(1, 2), result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет связку GaussNewtonOptimizer + L2Functional + PiecewiseLinearParametricFunction
    /// с узлами 0, 1, 2. На точках 0, 0.5, 1, 1.5, 2 передаются значения y = 1 + 2x.
    /// Из начальных значений узлов [0, 0, 0] оптимизатор должен восстановить значения в узлах
    /// [1, 3, 5] с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithPiecewiseLinearFunction_RecoversKnotValues()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 0.5, 1, 1.5, 2);
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new PiecewiseLinearParametricFunction([0, 1, 2]);

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0));

        TestAssert.VectorsClose(Vector(1, 3, 5), result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет требование GaussNewtonOptimizer к интерфейсу ILeastSquaresFunctional.
    /// Одному и тому же LinearParametricFunction передаются L1Functional (не реализует
    /// ILeastSquaresFunctional, хотя реализует IDifferentiableFunctional) и LInfFunctional
    /// (не реализует ни один из дифференцируемых интерфейсов). Оба вызова должны завершиться
    /// ArgumentException.
    /// </summary>
    [Fact]
    public void Minimize_WithNonLeastSquaresFunctional_ThrowsArgumentException()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 1);
        var optimizer = CreateGaussNewton();
        var parametric = new LinearParametricFunction();
        var l1 = new L1Functional(points, targets, VectorFactory);
        var linf = new LInfFunctional(points, targets);

        Assert.Throws<ArgumentException>(() => optimizer.Minimize(l1, parametric, Vector(0, 0)));
        Assert.Throws<ArgumentException>(() => optimizer.Minimize(linf, parametric, Vector(0, 0)));
    }


    /// <summary>
    /// Проверяет GaussNewtonOptimizer + L2Functional + многомерную LinearParametricFunction
    /// в R^2 с параметрами [0.5, -1.25, 2]. Значения целевой функции вычисляются через саму
    /// параметрическую функцию на семи точках плоскости; из начальных [0, 0, 0] оптимизатор
    /// должен восстановить исходные коэффициенты с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithTwoDimensionalLinearFunction_RecoversPlaneCoefficients()
    {
        var trueParameters = Vector(0.5, -1.25, 2.0);
        var parametric = new LinearParametricFunction();
        var points = ExtendedTestData.Points(
            [0, 0], [1, 0], [0, 1], [1, 1], [2, -1], [-1, 2], [3, 2]);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет GaussNewtonOptimizer + L2Functional + LinearParametricFunction в R^3.
    /// Гиперплоскость с коэффициентами [-2, 0.75, -1.5, 3] задаёт значения на девяти
    /// точках трёхмерного пространства; из нулевых начальных параметров должны быть
    /// восстановлены все четыре коэффициента с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithThreeDimensionalLinearFunction_RecoversHyperplaneCoefficients()
    {
        var trueParameters = Vector(-2.0, 0.75, -1.5, 3.0);
        var parametric = new LinearParametricFunction();
        var points = ExtendedTestData.Points(
            [0, 0, 0], [1, 0, 0], [0, 1, 0], [0, 0, 1],
            [1, 1, 0], [1, 0, 1], [0, 1, 1], [1, 1, 1], [2, -1, 0.5]);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет GaussNewtonOptimizer + L2Functional + PiecewiseLinearParametricFunction
    /// с неравномерными узлами [0, 0.5, 2, 3.5] и значениями [2.5, -1, 4, 0.5].
    /// Целевые значения берутся в узлах и между ними; из [0, 0, 0, 0] оптимизатор должен
    /// восстановить значения в узлах с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNonUniformPiecewiseLinearFunction_RecoversKnotValues()
    {
        var trueParameters = Vector(2.5, -1.0, 4.0, 0.5);
        var parametric = new PiecewiseLinearParametricFunction([0, 0.5, 2, 3.5]);
        var points = ExtendedTestData.Points1D(0, 0.25, 0.5, 1.25, 2, 2.75, 3.5);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет GaussNewtonOptimizer + L2Functional + NaturalCubicSplineParametricFunction
    /// с неравномерными узлами [0, 0.5, 1, 3, 4] и значениями [2, -1, 0, 3, 1].
    /// Целевые значения вычисляются сплайном с этими параметрами в девяти точках;
    /// из нулевых начальных значений должны быть восстановлены [2, -1, 0, 3, 1]
    /// с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNonUniformSplineFunction_RecoversKnotValues()
    {
        var trueParameters = Vector(2.0, -1.0, 0.0, 3.0, 1.0);
        var parametric = new NaturalCubicSplineParametricFunction([0, 0.5, 1, 3, 4]);
        var points = ExtendedTestData.Points1D(0, 0.25, 0.5, 0.75, 1, 2, 3, 3.5, 4);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, GaussNewtonTolerance);
    }

    /// <summary>
    /// Проверяет, что GaussNewtonOptimizer + L2Functional требует от связанной функции
    /// реализации IDifferentiableFunction для построения якобиана. PolynomialParametricFunction
    /// возвращает IFunction без IDifferentiableFunction, поэтому вызов Minimize должен
    /// выбросить ArgumentException.
    /// </summary>
    [Fact]
    public void Minimize_L2WithPolynomialFunction_ThrowsArgumentException()
    {
        var parametric = new PolynomialParametricFunction();
        var points = ExtendedTestData.Points1D(0, 1, 2);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, Vector(1, 2, 3), points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        Assert.Throws<ArgumentException>(() =>
            CreateGaussNewton().Minimize(functional, parametric, Vector(0, 0, 0)));
    }

    /// <summary>
    /// Проверяет GaussNewtonOptimizer + L2Functional на несовместных данных с шумом:
    /// точки x = 0, 1, 2, 3 и значения y = 2.5, 4, 8.5, 10, не лежащие на одной прямой.
    /// Аналитическое решение МНК для этих данных равно [2.2, 2.7]. Из далёкой начальной
    /// точки [10, -10] оптимизатор должен прийти в МНК-решение с точностью 1e-8.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNoisyLinearData_ConvergesToLeastSquaresSolution()
    {
        var points = ExtendedTestData.Points1D(0, 1, 2, 3);
        double[] targets = [2.5, 4.0, 8.5, 10.0];
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new LinearParametricFunction();

        var result = CreateGaussNewton().Minimize(functional, parametric, Vector(10, -10));

        TestAssert.VectorsClose(Vector(2.2, 2.7), result, GaussNewtonTolerance);
    }
}
