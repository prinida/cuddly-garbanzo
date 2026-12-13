namespace Optimization.Optimizers.StopCriteria.States;

public readonly struct TemperatureInfo
{
    public double Value { get; }

    public TemperatureInfo(double value) => Value = value;
}
