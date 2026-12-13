using Optimization.Optimizers.Randomness;

namespace Optimization.Optimizers.AcceptanceCriteria;

public sealed class MetropolisAcceptanceCriterion : IAnnealingAcceptanceCriterion
{
    private readonly IRandomSource _random;

    public MetropolisAcceptanceCriterion(IRandomSource random)
    {
        _random = random;
    }

    public bool Accept(double delta, double temperature)
        => delta < 0 || _random.NextDouble() < Math.Exp(-delta / temperature);
}
