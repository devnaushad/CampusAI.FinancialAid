using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Application.Abstractions.Agents.Submission
{
    public sealed class ChatService(IFinancialAidSubmissionAgent agent)
    {
        public async Task<string> SendAsync(long pidm, string sessionId, string message, CancellationToken ct)
            => await agent.HandleMessageAsync(pidm, sessionId, message, ct);
    }
}
