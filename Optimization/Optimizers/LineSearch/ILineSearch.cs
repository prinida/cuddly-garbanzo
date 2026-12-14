namespace Optimization.Optimizers.LineSearch;

public interface ILineSearch
{
    double FindMinimum(Func<double, double> objective, double left, double right);
}