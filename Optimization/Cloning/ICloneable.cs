namespace Optimization.Cloning;

public interface ICloneable<out T>
{
    T Clone();
}
