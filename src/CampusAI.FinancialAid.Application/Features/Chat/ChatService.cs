using CampusAI.FinancialAid.Application.Abstractions.Services;

namespace CampusAI.FinancialAid.Application.Features.Chat;

public sealed class ChatService(IChatAgent chatAgent)
{
    public Task<ChatAgentReply> AskAsync(
        string message,
        string? conversationId,
        CancellationToken cancellationToken)
    {
        return chatAgent.AskAsync(message, conversationId, cancellationToken);
    }
}
