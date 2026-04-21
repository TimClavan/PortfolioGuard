using PortfolioGuard.Core.Models;
using System.Net.Http.Json;

namespace PortfolioGuard.Web.Services;

/// <summary>
/// Client service for interacting with risk analysis API
/// </summary>
public interface IRiskAnalysisClient
{
    Task<RiskAnalysisResult> AnalyzePortfolioAsync(string portfolioId, string scenarioId);
    Task<IEnumerable<RiskScenario>> GetScenariosAsync();
    Task<RiskScenario> CreateScenarioAsync(RiskScenario scenario);
}

public class RiskAnalysisClient : IRiskAnalysisClient
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "api/risk";

    public RiskAnalysisClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<RiskAnalysisResult> AnalyzePortfolioAsync(string portfolioId, string scenarioId)
    {
        return await _httpClient.GetFromJsonAsync<RiskAnalysisResult>(
            $"{BaseUrl}/analyze/{portfolioId}/{scenarioId}") ?? new RiskAnalysisResult();
    }

    public async Task<IEnumerable<RiskScenario>> GetScenariosAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<RiskScenario>>($"{BaseUrl}/scenarios") 
            ?? Enumerable.Empty<RiskScenario>();
    }

    public async Task<RiskScenario> CreateScenarioAsync(RiskScenario scenario)
    {
        var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}/scenarios", scenario);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<RiskScenario>() ?? new RiskScenario();
    }
}
