namespace CampusAI.FinancialAid.Application.Abstractions.Services;

public interface IChatAgent
{
    Task<ChatAgentReply> AskAsync(
        string message,
        string? conversationId,
        CancellationToken cancellationToken);
}

public sealed record ChatAgentReply(string Message, string? ConversationId);

public sealed class ChatAgentNotConfiguredException : Exception
{
    public ChatAgentNotConfiguredException()
        : base("No chat agent implementation has been configured.")
    {
    }
}
