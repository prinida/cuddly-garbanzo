namespace Optimization.Optimizers.Perturbations;

public interface IAnnealingPerturbation
{
    double Sample(double currentValue, double amplitude);
}
