using System.ComponentModel;
using System.Text.Json;
using Microsoft.SemanticKernel;

namespace AdvisorService.Plugins;

public class PortfolioPlugin
{
    // Simulation du Repository pour l'exemple
    
    [KernelFunction, Description("Get current portfolio allocation")]
    public async Task<string> GetAllocationAsync(
        [Description("Client UUID")] string clientId)
    {
        // Simulation de données
        var allocation = new[]
        {
            new { Class = "Equities", Weight = 0.60 },
            new { Class = "Bonds", Weight = 0.30 },
            new { Class = "Cash", Weight = 0.10 }
        };

        return JsonSerializer.Serialize(allocation);
    }

    [KernelFunction, Description("Calculate risk score based on volatility")]
    public async Task<double> CalculateRiskAsync(
        [Description("Client UUID")] string clientId)
    {
        // Simulation d'un calcul de VaR (Value at Risk)
        return 0.125; // 12.5% de risque estimé
    }
}
