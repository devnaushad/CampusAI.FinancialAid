using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Application.Abstractions.Agents.Submission
{
    public interface IFinancialAidSubmissionAgent
    {
        Task<string> HandleMessageAsync(long pidm, string sessionId, string userMessage, CancellationToken ct);
    }
}
