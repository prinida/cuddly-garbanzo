using Optimization.Algebra.Extensions;
using Optimization.Algebra.Interfaces;

namespace Optimization.Optimizers.BestTracking.Trackers;

public sealed class BestTracker : IBestTracker
{
    private readonly IVector _best;
    private double _bestValue;
    private int _stagnationCounter;

    internal BestTracker(IVector initial, double initialValue)
    {
        _best = initial.Clone();
        _bestValue = initialValue;
        _stagnationCounter = 0;
    }

    public IVector Best => _best;

    public int StagnationCounter => _stagnationCounter;

    public void Update(IVector current, double currentValue)
    {
        if (currentValue < _bestValue)
        {
            _bestValue = currentValue;
            current.CopyInto(_best);
            _stagnationCounter = 0;
        }
        else
        {
            _stagnationCounter++;
        }
    }

    public void IncrementStagnation() => _stagnationCounter++;
}
