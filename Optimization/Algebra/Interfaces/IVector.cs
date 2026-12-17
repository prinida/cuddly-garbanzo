using Optimization.Cloning;

namespace Optimization.Algebra.Interfaces;

public interface IVector : ICloneable<IVector>
{
    int Count { get; }

    double Get(int index);

    void Set(int index, double value);

    IVector Add(IVector other);

    IVector Subtract(IVector other);
    
    IVector Scale(double factor);
    
    IVector Negate();
    
    double Norm();
    
    double NormSquared();
}
