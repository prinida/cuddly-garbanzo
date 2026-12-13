namespace Optimization.Optimizers.Randomness;

public interface IRandomSource
{
    double NextDouble();

    int Next(int maxValue);
}
