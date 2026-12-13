namespace Optimization.Optimizers.AcceptanceCriteria;

public interface IAnnealingAcceptanceCriterion
{
    bool Accept(double delta, double temperature);
}
