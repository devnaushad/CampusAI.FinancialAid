using CampusAI.FinancialAid.Application.Abstractions.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;

namespace CampusAI.FinancialAid.Infrastructure.Agents;

public sealed class FoundryChatAgent(
    IChatClient chatClient,
    IMemoryCache memoryCache) : IChatAgent
{
    private const int MaximumHistoryMessages = 40;
    private static readonly TimeSpan ConversationLifetime = TimeSpan.FromMinutes(30);

    private const string SystemPrompt = """
        You are the CampusAI Student Financial Aid information assistant.
        Answer general questions about financial aid clearly and politely.
        Do not claim that an application has been prepared, saved, or submitted.
        Do not promise eligibility or approval, and do not request student IDs, PIDM, or credentials.
        You cannot access personal student records; direct account-specific questions to the appropriate university office.
        """;

    public async Task<ChatAgentReply> AskAsync(
        string message,
        string? conversationId,
        CancellationToken cancellationToken)
    {
        var id = string.IsNullOrWhiteSpace(conversationId)
            ? Guid.NewGuid().ToString("N")
            : conversationId;
        var cacheKey = $"financial-aid-chat:{id}";
        var conversation = memoryCache.GetOrCreate(cacheKey, entry =>
        {
            entry.SlidingExpiration = ConversationLifetime;
            return new Conversation();
        }) ?? throw new InvalidOperationException("Unable to create chat conversation state.");

        await conversation.Gate.WaitAsync(cancellationToken);
        try
        {
            var messages = new List<ChatMessage>(conversation.Messages.Count + 2)
            {
                new(ChatRole.System, SystemPrompt)
            };
            messages.AddRange(conversation.Messages);
            messages.Add(new ChatMessage(ChatRole.User, message));

            var response = await chatClient.GetResponseAsync(
                messages,
                cancellationToken: cancellationToken);

            conversation.Messages.Add(new ChatMessage(ChatRole.User, message));
            conversation.Messages.AddRange(response.Messages);
            TrimHistory(conversation.Messages);

            return new ChatAgentReply(response.Text, id);
        }
        finally
        {
            conversation.Gate.Release();
        }
    }

    private static void TrimHistory(List<ChatMessage> messages)
    {
        while (messages.Count > MaximumHistoryMessages)
        {
            messages.RemoveRange(0, Math.Min(2, messages.Count));
        }
    }

    private sealed class Conversation
    {
        public SemaphoreSlim Gate { get; } = new(1, 1);
        public List<ChatMessage> Messages { get; } = [];
    }
}
