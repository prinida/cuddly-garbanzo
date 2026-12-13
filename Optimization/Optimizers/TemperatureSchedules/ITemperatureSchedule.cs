namespace Optimization.Optimizers.TemperatureSchedules;

public interface ITemperatureSchedule
{
    double Initial { get; }

    double Next(double current);
}
