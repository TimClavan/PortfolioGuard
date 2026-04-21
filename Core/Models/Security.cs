namespace PortfolioGuard.Core.Models;

/// <summary>
/// Represents a security (stock or ETF) in a portfolio
/// </summary>
public class Security
{
    public string Ticker { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public SecurityType Type { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal DailyVolatility { get; set; }
    public decimal Beta { get; set; }
    public DateTime LastUpdated { get; set; }
}

public enum SecurityType
{
    Stock,
    ETF
}
