namespace Optimization.Optimizers.Perturbations;

public sealed class UniformAnnealingPerturbation : IAnnealingPerturbation
{
    private readonly Random _random;

    public UniformAnnealingPerturbation(Random random) => _random = random;

    public double Sample(double currentValue, double amplitude)
        => (_random.NextDouble() * 2 - 1) * amplitude * (1 + Math.Abs(currentValue));
}
