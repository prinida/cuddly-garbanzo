using Optimization.Cloning;

namespace Optimization.Algebra.Interfaces;

public interface IVector : IList<double>, ICloneable<IVector>;
