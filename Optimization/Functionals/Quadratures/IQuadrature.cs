namespace Optimization.Functionals.Quadratures;

public interface IQuadrature
{
    /// <summary>Строит узлы и веса одномерной формулы для отрезка [a, b], a &lt; b.</summary>
    QuadratureRule Build(double a, double b);
}