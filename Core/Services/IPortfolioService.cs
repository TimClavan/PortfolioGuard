using PortfolioGuard.Core.Models;

namespace PortfolioGuard.Core.Services;

/// <summary>
/// Service for portfolio management operations
/// </summary>
public interface IPortfolioService
{
    /// <summary>
    /// Creates a new portfolio
    /// </summary>
    Task<Portfolio> CreatePortfolioAsync(string name);
    
    /// <summary>
    /// Retrieves a portfolio by ID
    /// </summary>
    Task<Portfolio?> GetPortfolioAsync(string portfolioId);
    
    /// <summary>
    /// Adds a position to a portfolio
    /// </summary>
    Task<Portfolio> AddPositionAsync(string portfolioId, Position position);
    
    /// <summary>
    /// Removes a position from a portfolio
    /// </summary>
    Task<Portfolio> RemovePositionAsync(string portfolioId, string positionId);
    
    /// <summary>
    /// Updates a position in a portfolio
    /// </summary>
    Task<Portfolio> UpdatePositionAsync(string portfolioId, Position position);
    
    /// <summary>
    /// Deletes a portfolio
    /// </summary>
    Task DeletePortfolioAsync(string portfolioId);
}
