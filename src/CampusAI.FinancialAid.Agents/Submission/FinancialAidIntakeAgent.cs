using CampusAI.FinancialAid.Application.Abstractions.Agents.Submission;
using CampusAI.FinancialAid.Application.Abstractions.Persistence.Submission;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace CampusAI.FinancialAid.Agents.Submission;

public sealed class FinancialAidSubmissionAgent(
    IChatClient foundryChatClient,
    IFinancialAidSubmissionRepository submissionRepository)
    : IFinancialAidSubmissionAgent
{
    public async Task<string> HandleMessageAsync(
        long pidm,
        string sessionId,
        string userMessage,
        CancellationToken ct)
    {
        var tools = new FinancialAidSubmissionTools(
            submissionRepository,
            pidm,
            sessionId,
            ct).CreateTools();

        var agent = new ChatClientAgent(
            foundryChatClient,
            new ChatClientAgentOptions
            {
                Name = "CampusAI-FinancialAid-SubmissionAgent",
                ChatOptions = new ChatOptions
                {
                    Instructions = SubmissionAgentInstructions.SystemPrompt,
                    Temperature = 0.1f,
                    MaxOutputTokens = 1200,
                    Tools = tools
                }
            });

        var session = await agent.CreateSessionAsync(cancellationToken: ct);
        var response = await agent.RunAsync(
            userMessage,
            session,
            cancellationToken: ct);

        return response.ToString();
    }
}
