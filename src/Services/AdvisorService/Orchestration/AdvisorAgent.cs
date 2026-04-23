using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Planning;

namespace AdvisorService.Orchestration;

public record ClientProfile(string Name, int Age, string RiskTolerance, decimal PortfolioValue, string InvestmentGoal);
public record AdviceResult(string Advice, string[] ToolsUsed);

public class AdvisorAgent
{
    private readonly Kernel _kernel;

    public AdvisorAgent(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<AdviceResult> GenerateAdviceAsync(ClientProfile profile)
    {
        var chat = _kernel.GetRequiredService<IChatCompletionService>();
        
        var history = new ChatHistory();
        history.AddSystemMessage("You are a certified financial advisor (AMF). You provide professional, data-driven advice.");
        
        var ask = $"""
            Client {profile.Name}, age {profile.Age}, risk tolerance {profile.RiskTolerance}.
            Current portfolio: {profile.PortfolioValue}€.
            Goal: {profile.InvestmentGoal}.
            
            Please analyze the current allocation and suggest a rebalancing strategy.
            """;

        history.AddUserMessage(ask);

        // Simulation de l'invocation du plugin (Normalement via Planner ou Function Calling)
        var advice = await chat.GetChatMessageContentAsync(history, kernel: _kernel);

        return new AdviceResult(advice.Content!, new[] { "PortfolioPlugin", "MarketDataPlugin" });
    }
}
