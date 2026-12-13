using System.ComponentModel.DataAnnotations;
using CampusAI.FinancialAid.Application.Abstractions.Services;
using CampusAI.FinancialAid.Application.Features.Chat;
using Microsoft.AspNetCore.Mvc;

namespace CampusAI.FinancialAid.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(ChatService chatService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ChatResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<ChatResponse>> AskAsync(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var reply = await chatService.AskAsync(
                request.Message,
                request.ConversationId,
                cancellationToken);

            return Ok(new ChatResponse(reply.Message, reply.ConversationId));
        }
        catch (ChatAgentNotConfiguredException)
        {
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Chat agent is not configured",
                detail: "Register an IChatAgent implementation to handle chat requests.");
        }
        catch (System.Net.Http.HttpRequestException ex)
        {
            return Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Chat service unavailable",
                detail: $"Unable to reach the chat service. {ex.Message}");
        }
    }
}

public sealed class ChatRequest
{
    [Required]
    [StringLength(4000, MinimumLength = 1)]
    public string Message { get; init; } = string.Empty;

    public string? ConversationId { get; init; }
}

public sealed record ChatResponse(string Message, string? ConversationId);
