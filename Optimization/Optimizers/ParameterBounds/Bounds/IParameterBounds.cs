namespace Optimization.Optimizers.ParameterBounds.Bounds;

public interface IParameterBounds
{
    double Clamp(double value, int index);
}
