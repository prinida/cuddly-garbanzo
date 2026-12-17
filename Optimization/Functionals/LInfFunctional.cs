using Optimization.Algebra.Interfaces;
using Optimization.Functionals.Base;
using Optimization.Functionals.Interfaces;
using Optimization.Functions.Interfaces;

namespace Optimization.Functionals;

/// <summary>
/// F(f) = max_i |f(x_i) - y_i|
/// </summary>
public sealed class LInfFunctional : PointwiseFunctionalBase, IFunctional
{
    public LInfFunctional(IEnumerable<IVector> points, IEnumerable<double> targets)
        : base(points, targets) { }

    public double Value(IFunction function)
    {
        RequireFunction(function);

        var max = 0.0;
        for (int i = 0; i < PointCount; i++)
        {
            var r = Math.Abs(ResidualAt(function, i));
            
            if (r > max || double.IsNaN(r))
                max = r;
        }

        return max;
    }
}