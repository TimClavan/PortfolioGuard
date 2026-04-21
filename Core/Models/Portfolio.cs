namespace PortfolioGuard.Core.Models;

/// <summary>
/// Represents a portfolio containing multiple security positions
/// </summary>
public class Portfolio
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public List<Position> Positions { get; set; } = new();
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime LastModified { get; set; } = DateTime.UtcNow;
    
    public decimal TotalValue => Positions.Sum(p => p.Value);
    public decimal TotalQuantity => Positions.Sum(p => p.Quantity);
}

/// <summary>
/// Represents a position (holding) in a portfolio
/// </summary>
public class Position
{
    public string SecurityId { get; set; } = string.Empty;
    public Security? Security { get; set; }
    public decimal Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public DateTime PurchaseDate { get; set; }
    
    public decimal Value => Security?.CurrentPrice * Quantity ?? 0;
    public decimal GainLoss => (Security?.CurrentPrice - PurchasePrice) * Quantity ?? 0;
    public decimal PercentageGainLoss => PurchasePrice != 0 
        ? ((Security?.CurrentPrice - PurchasePrice) / PurchasePrice) * 100 ?? 0 
        : 0;
}
