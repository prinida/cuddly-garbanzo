using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.GradientCalculators;

public interface IGradientCalculator
{
    IVector ComputeGradient(IMatrix jacobian, IVector residual);
}
