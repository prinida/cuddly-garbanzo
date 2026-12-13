namespace Optimization.Optimizers.ParameterBounds.Bounds;

public sealed class Unbounded : IParameterBounds
{
    public double Clamp(double value, int index) => value;
}
