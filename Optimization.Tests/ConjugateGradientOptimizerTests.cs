using Optimization.Functionals;
using Optimization.Functions.Parametric;
using Optimization.Tests.Support;
using Xunit;
using static Optimization.Tests.Support.OptimizerTestKit;

namespace Optimization.Tests;

public sealed class ConjugateGradientOptimizerTests
{
    /// <summary>
    /// Проверяет связку ConjugateGradientFletcherReevesOptimizer + L2Functional +
    /// LinearParametricFunction. На точках x = -1, 0, 1, 2 передаются значения y = 1 + 2x.
    /// Из начальных параметров [0, 0] должен быть получен результат [1, 2] с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L2WithLinearFunction_RecoversParameters()
    {
        var (points, targets) = CreateLineSamples(1, 2, -1, 0, 1, 2);
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new LinearParametricFunction();

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0));

        TestAssert.VectorsClose(Vector(1, 2), result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет связку ConjugateGradientFletcherReevesOptimizer + L2Functional +
    /// PiecewiseLinearParametricFunction с узлами 0, 1, 2. На точках 0, 0.5, 1, 1.5, 2
    /// передаются значения y = 1 + 2x. Из начальных значений узлов [0, 0, 0] оптимизатор
    /// должен восстановить [1, 3, 5] с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L2WithPiecewiseLinearFunction_RecoversKnotValues()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 0.5, 1, 1.5, 2);
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new PiecewiseLinearParametricFunction([0, 1, 2]);

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0));

        TestAssert.VectorsClose(Vector(1, 3, 5), result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет требование ConjugateGradientFletcherReevesOptimizer к интерфейсу
    /// IDifferentiableFunctional. В качестве функционала передаётся LInfFunctional,
    /// который реализует только IFunctional, а функция — LinearParametricFunction.
    /// Минимизация должна завершиться ArgumentException.
    /// </summary>
    [Fact]
    public void Minimize_WithNonDifferentiableFunctional_ThrowsArgumentException()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 1);
        var functional = new LInfFunctional(points, targets);
        var parametric = new LinearParametricFunction();

        Assert.Throws<ArgumentException>(() =>
            CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0)));
    }


    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer + L2Functional + многомерную
    /// LinearParametricFunction в R^2 с коэффициентами [0.5, -1.25, 2]. Значения на семи
    /// точках плоскости порождаются той же моделью; из [0, 0, 0] должны быть восстановлены
    /// исходные коэффициенты с точностью 1e-5.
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

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer + L2Functional + LinearParametricFunction
    /// в R^3 на гиперплоскости с коэффициентами [-2, 0.75, -1.5, 3]. Данные задаются
    /// в девяти точках трёхмерного пространства; из нулевого вектора параметров должны
    /// быть найдены исходные коэффициенты с точностью 1e-5.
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

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer + L2Functional +
    /// PiecewiseLinearParametricFunction с неравномерными узлами [0, 0.5, 2, 3.5]
    /// и значениями [2.5, -1, 4, 0.5]. Целевые значения берутся в узлах и между ними;
    /// из нулевого вектора должны быть восстановлены значения в узлах с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNonUniformPiecewiseLinearFunction_RecoversKnotValues()
    {
        var trueParameters = Vector(2.5, -1.0, 4.0, 0.5);
        var parametric = new PiecewiseLinearParametricFunction([0, 0.5, 2, 3.5]);
        var points = ExtendedTestData.Points1D(0, 0.25, 0.5, 1.25, 2, 2.75, 3.5);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer + L2Functional +
    /// NaturalCubicSplineParametricFunction с неравномерными узлами [0, 1, 2.5, 4]
    /// и значениями [1.5, -0.5, 2, 0]. Данные порождаются сплайном в узлах и промежуточных
    /// точках; из нулевых начальных значений должны быть восстановлены [1.5, -0.5, 2, 0]
    /// с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNonUniformSplineFunction_RecoversKnotValues()
    {
        var trueParameters = Vector(1.5, -0.5, 2.0, 0.0);
        var parametric = new NaturalCubicSplineParametricFunction([0, 1, 2.5, 4]);
        var points = ExtendedTestData.Points1D(0, 0.5, 1, 1.75, 2.5, 3.25, 4);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, trueParameters, points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0, 0));

        TestAssert.VectorsClose(trueParameters, result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer с L1Functional и
    /// LinearParametricFunction. L1Functional реализует IDifferentiableFunctional,
    /// поэтому допустим для метода сопряжённых градиентов. На точках 0, 1, 2, 3 заданы
    /// значения y = 1 + 2x; из [0, 0] должны быть найдены параметры [1, 2] с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L1WithLinearFunction_FindsParameters()
    {
        var (points, targets) = CreateLineSamples(1, 2, 0, 1, 2, 3);
        var functional = new L1Functional(points, targets, VectorFactory);
        var parametric = new LinearParametricFunction();

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0));

        TestAssert.VectorsClose(Vector(1, 2), result, ConjugateGradientTolerance);
    }

    /// <summary>
    /// Проверяет, что ConjugateGradientFletcherReevesOptimizer + L2Functional требуют
    /// от параметрической функции реализации IDifferentiableFunction. Bind у
    /// PolynomialParametricFunction возвращает только IFunction, поэтому вызов Minimize
    /// должен выбросить ArgumentException.
    /// </summary>
    [Fact]
    public void Minimize_L2WithPolynomialFunction_ThrowsArgumentException()
    {
        var parametric = new PolynomialParametricFunction();
        var points = ExtendedTestData.Points1D(0, 1, 2);
        var (samplePoints, targets) = ExtendedTestData.CreateSamples(parametric, Vector(1, 2, 3), points);
        var functional = new L2Functional(samplePoints, targets, VectorFactory, MatrixFactory);

        Assert.Throws<ArgumentException>(() =>
            CreateConjugateGradient().Minimize(functional, parametric, Vector(0, 0, 0)));
    }

    /// <summary>
    /// Проверяет ConjugateGradientFletcherReevesOptimizer + L2Functional на несовместных
    /// данных с шумом: точки x = 0, 1, 2, 3 и значения y = 2.5, 4, 8.5, 10.
    /// МНК-решение для прямой y = p0 + p1*x равно [2.2, 2.7]; из [10, -10] метод
    /// сопряжённых градиентов с линейным поиском должен найти его с точностью 1e-5.
    /// </summary>
    [Fact]
    public void Minimize_L2WithNoisyLinearData_ConvergesToLeastSquaresSolution()
    {
        var points = ExtendedTestData.Points1D(0, 1, 2, 3);
        double[] targets = [2.5, 4.0, 8.5, 10.0];
        var functional = new L2Functional(points, targets, VectorFactory, MatrixFactory);
        var parametric = new LinearParametricFunction();

        var result = CreateConjugateGradient().Minimize(functional, parametric, Vector(10, -10));

        TestAssert.VectorsClose(Vector(2.2, 2.7), result, ConjugateGradientTolerance);
    }
}
