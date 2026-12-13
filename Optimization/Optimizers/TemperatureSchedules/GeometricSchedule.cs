namespace Optimization.Optimizers.TemperatureSchedules;

public sealed class GeometricSchedule : ITemperatureSchedule
{
    private readonly double _coolingRate;
    
    public double Initial { get; }

    public GeometricSchedule(double initial, double coolingRate)
    {
        Initial = initial;
        _coolingRate = coolingRate;
    }

    public double Next(double current) => current * _coolingRate;
}
