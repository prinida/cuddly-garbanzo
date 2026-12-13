using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.BestTracking.Trackers;

public interface IBestTracker
{
    IVector Best { get; }

    int StagnationCounter { get; }

    void Update(IVector current, double currentValue);

    void IncrementStagnation();
}
