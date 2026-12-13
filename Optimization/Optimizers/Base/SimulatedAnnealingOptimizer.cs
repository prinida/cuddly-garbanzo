using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;
using Optimization.Optimizers.AcceptanceCriteria;
using Optimization.Optimizers.BestTracking.Factory;
using Optimization.Optimizers.Interfaces;
using Optimization.Optimizers.ParameterBounds.Factory;
using Optimization.Optimizers.Perturbations;
using Optimization.Optimizers.Randomness;
using Optimization.Optimizers.StopCriteria.Checkers;
using Optimization.Optimizers.TemperatureSchedules;

namespace Optimization.Optimizers.Base;

public sealed class SimulatedAnnealingOptimizer : IOptimizer
{
    private readonly IRandomSource _random;
    private readonly IParameterBoundsFactory _boundsFactory;
    private readonly IBestTrackerFactory _bestTrackerFactory;
    private readonly IAnnealingStopChecker _stopChecker;
    private readonly IAnnealingPerturbation _perturbation;
    private readonly IAnnealingAcceptanceCriterion _acceptance;
    private readonly ITemperatureSchedule _temperatureSchedule;
    private readonly double _stepScale;
    private readonly double _temperatureStepExponent;
    private readonly double _inverseInitialTemperature;

    public SimulatedAnnealingOptimizer(
        IRandomSource random,
        IAnnealingStopChecker stopChecker,
        ITemperatureSchedule temperatureSchedule,
        IAnnealingPerturbation perturbation,
        IAnnealingAcceptanceCriterion acceptance,
        IParameterBoundsFactory boundsFactory,
        IBestTrackerFactory bestTrackerFactory,
        double stepScale = 0.1,
        double temperatureStepExponent = 0.5)
    {
        _random = random;
        _stopChecker = stopChecker;
        _temperatureSchedule = temperatureSchedule;
        _perturbation = perturbation;
        _acceptance = acceptance;
        _boundsFactory = boundsFactory;
        _bestTrackerFactory = bestTrackerFactory;
        _stepScale = stepScale;
        _temperatureStepExponent = temperatureStepExponent;
        _inverseInitialTemperature = 1.0 / temperatureSchedule.Initial;
    }

    public IVector Minimize(
        IFunctional objective,
        IParametricFunction function,
        IVector initialParameters,
        IVector? minimumParameters = default,
        IVector? maximumParameters = default)
    {
        int dimension = initialParameters.Count;
        if (dimension == 0)
        {
            throw new ArgumentException("Dimension of parameters must be non zero.");
        }

        var bounds = _boundsFactory.Create(minimumParameters, maximumParameters, dimension);
        
        var current = initialParameters.Clone();
        double currentValue = objective.Value(function.Bind(current));
        var tracker = _bestTrackerFactory.Create(current, currentValue);
        
        double temperature = _temperatureSchedule.Initial;

        for (int iteration = 0; ; iteration++)
        {
            int index = _random.Next(dimension);
            double oldValue = current[index];

            double amplitude = _stepScale * Math.Pow(temperature * _inverseInitialTemperature, _temperatureStepExponent);
            double newValue = oldValue + _perturbation.Sample(oldValue, amplitude);
            newValue = bounds.Clamp(newValue, index);
            current[index] = newValue;

            double neighborValue = objective.Value(function.Bind(current));
            double delta = neighborValue - currentValue;

            if (_acceptance.Accept(delta, temperature))
            {
                currentValue = neighborValue;
                tracker.Update(current, currentValue);
            }
            else
            {
                current[index] = oldValue;
                tracker.IncrementStagnation();
            }

            temperature = _temperatureSchedule.Next(temperature);

            if (_stopChecker.ShouldStop(iteration, tracker.StagnationCounter, temperature))
            {
                break;
            }
        }

        return tracker.Best;
    }
}
