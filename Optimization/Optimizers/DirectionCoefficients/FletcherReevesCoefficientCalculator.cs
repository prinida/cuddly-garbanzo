using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.DirectionCoefficients;

public sealed class FletcherReevesCoefficientCalculator : IConjugateGradientCoefficientCalculator
{
    public double Calculate(IVector newGradient, IVector previousGradient)
    {
        double newNormSquared = newGradient.NormSquared();
        double previousNormSquared = previousGradient.NormSquared();
        return newNormSquared / previousNormSquared;
    }
}