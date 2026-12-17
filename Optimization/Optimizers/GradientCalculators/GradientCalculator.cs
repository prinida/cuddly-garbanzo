using Optimization.Algebra.Interfaces;
using Optimization.Algebra.MatrixVectorMultipliers;

namespace Optimization.Optimizers.GradientCalculators;

public sealed class GradientCalculator : IGradientCalculator
{
    private readonly IMatrixVectorMultiplier _matrixVectorMultiplier;

    public GradientCalculator(IMatrixVectorMultiplier matrixVectorMultiplier) =>
        _matrixVectorMultiplier = matrixVectorMultiplier;

    public IVector ComputeGradient(IMatrix jacobian, IVector residual)
        => _matrixVectorMultiplier.Multiply(jacobian.Transpose(), residual);
}
