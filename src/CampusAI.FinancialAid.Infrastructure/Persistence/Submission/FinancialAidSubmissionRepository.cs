using CampusAI.FinancialAid.Application.Abstractions.Persistence.Submission;
using CampusAI.FinancialAid.Domain.Entities.Submission;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Infrastructure.Persistence.Submission
{
    public class FinancialAidSubmissionRepository : IFinancialAidSubmissionRepository
    {
        public async Task<SubmissionRequest?> GetPreparedDraftAsync(string sessionId, long pidm, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> HasOpenRequestAsync(long pidm, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task SaveDraftAsync(string sessionId, long pidm, SubmissionRequest draft, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<long> SubmitRequestAndEnqueueWorkflowAsync(string sessionId, SubmissionRequest newRequest, long pidm, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
