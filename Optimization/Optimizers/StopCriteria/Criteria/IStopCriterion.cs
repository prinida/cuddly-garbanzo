namespace Optimization.Optimizers.StopCriteria.Criteria;

public interface IStopCriterion<in TInfo>
{
    bool ShouldStop(TInfo info);
}
