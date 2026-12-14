namespace Optimization.Optimizers.LineSearch.Search;

public interface ILineSearch
{
    double FindMinimum(Func<double, double> objective, double left, double right);
}