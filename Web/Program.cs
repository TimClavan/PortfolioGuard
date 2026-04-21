using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PortfolioGuard.Web;
using PortfolioGuard.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Register API clients
builder.Services.AddScoped<IPortfolioClient, PortfolioClient>();
builder.Services.AddScoped<IRiskAnalysisClient, RiskAnalysisClient>();

await builder.Build().RunAsync();
