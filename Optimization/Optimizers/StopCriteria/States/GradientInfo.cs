using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.StopCriteria.States;

public readonly struct GradientInfo
{
    public IVector Gradient { get; }
    
    public GradientInfo(IVector gradient) => Gradient = gradient;
}