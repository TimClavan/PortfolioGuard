using PortfolioGuard.Core.Models;
using System.Net.Http.Json;

namespace PortfolioGuard.Web.Services;

/// <summary>
/// Client service for interacting with portfolio API
/// </summary>
public interface IPortfolioClient
{
    Task<Portfolio> CreatePortfolioAsync(string name);
    Task<Portfolio?> GetPortfolioAsync(string portfolioId);
    Task<IEnumerable<Portfolio>> GetAllPortfoliosAsync();
    Task<Portfolio> UpdatePortfolioAsync(Portfolio portfolio);
    Task DeletePortfolioAsync(string portfolioId);
}

public class PortfolioClient : IPortfolioClient
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "api/portfolios";

    public PortfolioClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Portfolio> CreatePortfolioAsync(string name)
    {
        var portfolio = new Portfolio { Name = name };
        var response = await _httpClient.PostAsJsonAsync(BaseUrl, portfolio);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Portfolio>() ?? new Portfolio();
    }

    public async Task<Portfolio?> GetPortfolioAsync(string portfolioId)
    {
        return await _httpClient.GetFromJsonAsync<Portfolio>($"{BaseUrl}/{portfolioId}");
    }

    public async Task<IEnumerable<Portfolio>> GetAllPortfoliosAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Portfolio>>(BaseUrl) ?? Enumerable.Empty<Portfolio>();
    }

    public async Task<Portfolio> UpdatePortfolioAsync(Portfolio portfolio)
    {
        var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{portfolio.Id}", portfolio);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Portfolio>() ?? new Portfolio();
    }

    public async Task DeletePortfolioAsync(string portfolioId)
    {
        var response = await _httpClient.DeleteAsync($"{BaseUrl}/{portfolioId}");
        response.EnsureSuccessStatusCode();
    }
}
