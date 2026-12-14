using Optimization.Cloning;

namespace Optimization.Algebra.Interfaces;

public interface IVector : IList<double>, ICloneable<IVector>
{
    IVector Add(IVector other);
    
    IVector Subtract(IVector other);
    
    IVector Scale(double factor);
    
    IVector Negate();

    double DotProduct(IVector other);
    
    double Norm();
    
    double NormSquared();
}
