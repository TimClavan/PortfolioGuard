namespace PortfolioGuard.Core.Models;

/// <summary>
/// Represents a risk scenario analysis configuration
/// </summary>
public class RiskScenario
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ScenarioType Type { get; set; }
    public Dictionary<string, decimal> ParameterValues { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Result of a risk scenario analysis
/// </summary>
public class RiskAnalysisResult
{
    public string ScenarioId { get; set; } = string.Empty;
    public string PortfolioId { get; set; } = string.Empty;
    public RiskMetrics Metrics { get; set; } = new();
    public Dictionary<string, PositionRiskImpact> PositionImpacts { get; set; } = new();
    public DateTime AnalyzedDate { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Risk metrics for a portfolio
/// </summary>
public class RiskMetrics
{
    public decimal ValueAtRisk { get; set; } // VaR - maximum potential loss
    public decimal ConditionalValueAtRisk { get; set; } // CVaR - expected loss given worst case
    public decimal MaxDrawdown { get; set; }
    public decimal PortfolioVolatility { get; set; }
    public decimal Sharpe { get; set; }
    public decimal ExpectedReturn { get; set; }
}

/// <summary>
/// Impact of a risk scenario on a specific position
/// </summary>
public class PositionRiskImpact
{
    public string PositionId { get; set; } = string.Empty;
    public decimal PriceChange { get; set; }
    public decimal PriceChangePercent { get; set; }
    public decimal ValueImpact { get; set; }
    public decimal ValueImpactPercent { get; set; }
}

public enum ScenarioType
{
    HistoricalEvent,
    StressTest,
    MonteCarloSimulation,
    MarketCrash,
    InterestRateShift,
    VolumeShift,
    CorrelationChange,
    Custom
}
