using PortfolioGuard.Core.Models;

namespace PortfolioGuard.Core.Analyzers;

/// <summary>
/// Interface for portfolio risk analysis
/// </summary>
public interface IPortfolioAnalyzer
{
    /// <summary>
    /// Analyzes portfolio risk under a specific scenario
    /// </summary>
    Task<RiskAnalysisResult> AnalyzeRiskAsync(Portfolio portfolio, RiskScenario scenario);
    
    /// <summary>
    /// Calculates Value at Risk (VaR)
    /// </summary>
    decimal CalculateValueAtRisk(Portfolio portfolio, decimal confidenceLevel);
    
    /// <summary>
    /// Calculates portfolio volatility
    /// </summary>
    decimal CalculatePortfolioVolatility(Portfolio portfolio);
    
    /// <summary>
    /// Calculates expected return
    /// </summary>
    decimal CalculateExpectedReturn(Portfolio portfolio);
}
