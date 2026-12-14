using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;
using Optimization.Optimizers.DirectionCoefficients;
using Optimization.Optimizers.Interfaces;
using Optimization.Optimizers.LineSearch.Bracketing;
using Optimization.Optimizers.LineSearch.Search;
using Optimization.Optimizers.StopCriteria.Checkers;

namespace Optimization.Optimizers.Base.Methods;

public sealed class ConjugateGradientFletcherReevesOptimizer : IOptimizer
{
    private readonly ILineSearch _lineSearch;
    private readonly IIntervalBracketing _bracketing;
    private readonly IConjugateGradientStopChecker _stopChecker;
    private readonly IConjugateGradientCoefficientCalculator _coefficientCalculator;

    public ConjugateGradientFletcherReevesOptimizer(
        ILineSearch lineSearch,
        IIntervalBracketing bracketing,
        IConjugateGradientStopChecker stopChecker,
        IConjugateGradientCoefficientCalculator coefficientCalculator)
    {
        _lineSearch = lineSearch;
        _bracketing = bracketing;
        _stopChecker = stopChecker;
        _coefficientCalculator = coefficientCalculator;
    }

    public IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector? minimumParameters = default,
        IVector? maximumParameters = default)
    {
        if (objective is not IDifferentiableFunctional differentiable)
        {
            throw new ArgumentException("Fletcher-Reeves requires a differentiable functional.", nameof(objective));
        }

        int restartPeriod = initialParameters.Count;

        var x = initialParameters.Clone();
        var gradient = ComputeGradient(differentiable, function, x);
        var direction = gradient.Negate();

        for (int i = 1; !_stopChecker.ShouldStop(gradient, i); i++)
        {
            var directionalObjective = BuildDirectionalObjective(objective, function, x, direction);
            double lambda = FindOptimalStep(directionalObjective);

            x = x.Add(direction.Scale(lambda));
            var newGradient = ComputeGradient(differentiable, function, x);

            double directionCoeff = _coefficientCalculator.Calculate(newGradient, gradient);
            direction = newGradient.Negate().Add(direction.Scale(directionCoeff));

            if (i % restartPeriod == 0)
            {
                direction = newGradient.Negate();
            }

            gradient = newGradient;
        }

        return x;
    }

    private static IVector ComputeGradient(IDifferentiableFunctional functional, IParametricFunction function,
        IVector point) => functional.Gradient(function.Bind(point));

    private static Func<double, double> BuildDirectionalObjective(
        IFunctional objective, IParametricFunction function, IVector point, IVector direction)
    {
        return lambda =>
        {
            var step = direction.Scale(lambda);
            var shiftedPoint = point.Add(step);
            var boundFunction = function.Bind(shiftedPoint);
            return objective.Value(boundFunction);
        };
    }

    private double FindOptimalStep(Func<double, double> directionalObjective)
    {
        var interval = _bracketing.Bracket(directionalObjective, 0);
        return _lineSearch.FindMinimum(directionalObjective, interval.Left, interval.Right);
    }
}