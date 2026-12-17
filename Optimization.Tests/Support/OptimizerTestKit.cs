using Optimization.Algebra.Base;
using Optimization.Algebra.Factories;
using Optimization.Algebra.Fibonacci;
using Optimization.Algebra.Interfaces;
using Optimization.Algebra.LinearSystems.AugmentedMatrixBuilders;
using Optimization.Algebra.LinearSystems.BackSubstitution;
using Optimization.Algebra.LinearSystems.Decorators;
using Optimization.Algebra.LinearSystems.Pivoting;
using Optimization.Algebra.LinearSystems.Solvers;
using Optimization.Algebra.MatrixVectorMultipliers;
using Optimization.Optimizers.AcceptanceCriteria;
using Optimization.Optimizers.Base.Methods;
using Optimization.Optimizers.BestTracking.Factory;
using Optimization.Optimizers.DirectionCoefficients;
using Optimization.Optimizers.FibonacciIterationsEstimation;
using Optimization.Optimizers.GradientCalculators;
using Optimization.Optimizers.LineSearch.Bracketing;
using Optimization.Optimizers.LineSearch.Search;
using Optimization.Optimizers.ParameterBounds.Bounds;
using Optimization.Optimizers.ParameterBounds.Factory;
using Optimization.Optimizers.Perturbations;
using Optimization.Optimizers.Randomness;
using Optimization.Optimizers.StopCriteria.Checkers;
using Optimization.Optimizers.StopCriteria.Criteria;
using Optimization.Optimizers.TemperatureSchedules;

namespace Optimization.Tests.Support;

internal static class OptimizerTestKit
{
    public static readonly IVectorFactory VectorFactory = new VectorFactory();

    public static readonly IMatrixFactory MatrixFactory = new MatrixFactory();

    public const double GaussNewtonTolerance = 1e-8;
    public const double ConjugateGradientTolerance = 1e-5;
    public const double SimulatedAnnealingTolerance = 1e-4;

    private const int MaxIterations = 1_000;
    private const double GradientTolerance = 1e-10;
    private const double LineSearchTolerance = 1e-8;
    private const int LineSearchMaxIterations = 1_000;
    private const double InitialBracketingStep = 1.0;

    private const int AnnealingIterationsPerDimension = 20_000;
    private const double AnnealingInitialTemperature = 1.0;
    private const double AnnealingFinalStepAmplitude = 1e-5;
    private const int AnnealingSeed = 42;

    public static IVector Vector(params double[] values) => new Vector(values);

    public static GaussNewtonOptimizer CreateGaussNewton()
    {
        return new GaussNewtonOptimizer(
            CreateLinearSystemSolver(),
            CreateGradientStopChecker(),
            new GradientCalculator(new MatrixVectorMultiplier(VectorFactory)));
    }

    public static ConjugateGradientFletcherReevesOptimizer CreateConjugateGradient()
    {
        return new ConjugateGradientFletcherReevesOptimizer(
            CreateFibonacciLineSearch(),
            new ExponentialBracketing(
                InitialBracketingStep,
                new IterationStopChecker(new MaxIterationsCriterion(LineSearchMaxIterations))),
            CreateGradientStopChecker(),
            new FletcherReevesCoefficientCalculator());
    }

    public static SimulatedAnnealingOptimizer CreateSimulatedAnnealing(IVector minimum, IVector maximum)
    {
        var dimension = minimum.Count;
        var iterations = AnnealingIterationsPerDimension * dimension;
        var stepScale = CalculateStepScale(minimum, maximum);
        var minimumTemperature = AnnealingInitialTemperature
            * Math.Pow(AnnealingFinalStepAmplitude / stepScale, 2);
        var coolingRate = Math.Pow(
            minimumTemperature / AnnealingInitialTemperature,
            1.0 / iterations);

        var random = new SeededRandomSource(AnnealingSeed);
        var schedule = new GeometricSchedule(AnnealingInitialTemperature, coolingRate);
        var stopChecker = new AnnealingStopChecker(
            new ConvergenceStopChecker(
                new IterationStopChecker(new MaxIterationsCriterion(iterations)),
                new StagnationCriterion(iterations / 5)),
            new TemperatureCriterion(minimumTemperature));

        return new SimulatedAnnealingOptimizer(
            random,
            stopChecker,
            schedule,
            new UniformAnnealingPerturbation(new Random(AnnealingSeed + 1)),
            new MetropolisAcceptanceCriterion(random),
            new ParameterBoundsFactory(new Unbounded()),
            new BestTrackerFactory(),
            stepScale);
    }

    public static (IVector[] Points, double[] Targets) CreateLineSamples(
        double intercept,
        double slope,
        params double[] xValues)
    {
        var points = new IVector[xValues.Length];
        var targets = new double[xValues.Length];
        for (var i = 0; i < xValues.Length; i++)
        {
            points[i] = Vector(xValues[i]);
            targets[i] = intercept + slope * xValues[i];
        }
        return (points, targets);
    }

    public static (IVector Minimum, IVector Maximum) CreateSymmetricBounds(params double[] expectedParameters)
    {
        var radius = 2 * expectedParameters.Max(Math.Abs);
        var minimum = new double[expectedParameters.Length];
        var maximum = new double[expectedParameters.Length];
        for (var i = 0; i < expectedParameters.Length; i++)
        {
            minimum[i] = -radius;
            maximum[i] = radius;
        }
        return (Vector(minimum), Vector(maximum));
    }

    private static double CalculateStepScale(IVector minimum, IVector maximum)
    {
        var maxWidth = 0.0;
        for (var i = 0; i < minimum.Count; i++)
        {
            maxWidth = Math.Max(maxWidth, maximum.Get(i) - minimum.Get(i));
        }
        return maxWidth / 8;
    }

    private static ILinearSystemSolver CreateLinearSystemSolver()
    {
        return new LinearSystemCheckingDecorator(
            new GaussianSolver(
                new AugmentedMatrixBuilder(MatrixFactory),
                new PartialPivotSelector(),
                new BackSubstitutor(VectorFactory)));
    }

    private static IGradientStopChecker CreateGradientStopChecker()
    {
        return new GradientStopChecker(
            new IterationStopChecker(new MaxIterationsCriterion(MaxIterations)),
            new GradientNormCriterion(GradientTolerance));
    }

    private static FibonacciLineSearch CreateFibonacciLineSearch()
    {
        var stopChecker = new LineSearchStopChecker(
            new IterationStopChecker(new MaxIterationsCriterion(LineSearchMaxIterations)),
            new IntervalCriterion(LineSearchTolerance));
        var calculator = new BinetFibonacciCalculator();
        return new FibonacciLineSearch(
            calculator,
            new FibonacciIterationEstimator(calculator, stopChecker),
            stopChecker);
    }
}
