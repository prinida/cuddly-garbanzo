namespace Optimization.Functionals.Quadratures;

/// <summary>Одномерная квадратурная формула: ∫ g ≈ Σ Weights[i] * g(Nodes[i]).</summary>
public sealed record QuadratureRule(double[] Nodes, double[] Weights);