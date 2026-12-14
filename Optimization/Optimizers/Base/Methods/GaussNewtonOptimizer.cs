using Optimization.Algebra.Interfaces;
using Optimization.Algebra.LinearSystems.Solvers;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;
using Optimization.Optimizers.GradientCalculators;
using Optimization.Optimizers.Interfaces;
using Optimization.Optimizers.StopCriteria.Checkers;

namespace Optimization.Optimizers.Base.Methods;

public sealed class GaussNewtonOptimizer : IOptimizer
{
    private readonly ILinearSystemSolver _linearSystemSolver;
    private readonly IGradientStopChecker _stopChecker;
    private readonly IGradientCalculator _gradientCalculator;

    public GaussNewtonOptimizer(
        ILinearSystemSolver linearSystemSolver,
        IGradientStopChecker stopChecker,
        IGradientCalculator gradientCalculator)
    {
        _linearSystemSolver = linearSystemSolver;
        _stopChecker = stopChecker;
        _gradientCalculator = gradientCalculator;
    }

    public IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector? minimumParameters = default,
        IVector? maximumParameters = default)
    {
        if (objective is not ILeastSquaresFunctional leastSquares)
        {
            throw new ArgumentException("Gauss-Newton requires a least-squares functional.", nameof(objective));
        }

        var parameters = initialParameters.Clone();

        for (int i = 1; ; i++)
        {
            var boundFunction = function.Bind(parameters);
            var residual = leastSquares.Residual(boundFunction);
            var jacobian = leastSquares.Jacobian(boundFunction);
            var gradient = _gradientCalculator.ComputeGradient(jacobian, residual);

            if (_stopChecker.ShouldStop(gradient, i))
            {
                break;
            }

            var gramMatrix = jacobian.ComputeGramMatrix();
            var step = _linearSystemSolver.Solve(gramMatrix, gradient.Negate());
            parameters = parameters.Add(step);
        }

        return parameters;
    }
}
