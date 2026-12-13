using Optimization.Algebra.Interfaces;
using Optimization.Optimizers.BestTracking.Trackers;

namespace Optimization.Optimizers.BestTracking.Factory;

public interface IBestTrackerFactory
{
    IBestTracker Create(IVector initial, double initialValue);
}