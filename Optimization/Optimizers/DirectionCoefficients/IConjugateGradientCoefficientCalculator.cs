using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.DirectionCoefficients;

public interface IConjugateGradientCoefficientCalculator
{
    double Calculate(IVector newGradient, IVector previousGradient);
}