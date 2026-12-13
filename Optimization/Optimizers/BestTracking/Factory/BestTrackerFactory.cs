using Optimization.Algebra.Interfaces;
using Optimization.Optimizers.BestTracking.Trackers;

namespace Optimization.Optimizers.BestTracking.Factory;

public sealed class BestTrackerFactory : IBestTrackerFactory
{
    public IBestTracker Create(IVector initial, double initialValue)
        => new BestTracker(initial, initialValue);
}
