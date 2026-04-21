using PortfolioGuard.Core.Models;

namespace PortfolioGuard.Core.Services;

/// <summary>
/// Service for security data management
/// </summary>
public interface ISecurityService
{
    /// <summary>
    /// Retrieves security information by ticker
    /// </summary>
    Task<Security?> GetSecurityAsync(string ticker);
    
    /// <summary>
    /// Adds or updates a security
    /// </summary>
    Task<Security> UpsertSecurityAsync(Security security);
    
    /// <summary>
    /// Gets all securities
    /// </summary>
    Task<IEnumerable<Security>> GetAllSecuritiesAsync();
    
    /// <summary>
    /// Updates current prices for securities
    /// </summary>
    Task UpdateSecurityPricesAsync(Dictionary<string, decimal> priceUpdates);
}
