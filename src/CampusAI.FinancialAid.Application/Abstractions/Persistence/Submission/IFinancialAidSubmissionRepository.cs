using CampusAI.FinancialAid.Domain.Entities.Submission;

namespace CampusAI.FinancialAid.Application.Abstractions.Persistence.Submission
{
    public interface IFinancialAidSubmissionRepository
    {
        Task<bool> HasOpenRequestAsync(long pidm, CancellationToken ct);

        Task SaveDraftAsync(string sessionId, long pidm, SubmissionRequest draft, CancellationToken ct);
       
        Task<SubmissionRequest?> GetPreparedDraftAsync(string sessionId, long pidm, CancellationToken ct);
        Task<long> SubmitRequestAndEnqueueWorkflowAsync(string sessionId, SubmissionRequest newRequest, long pidm, CancellationToken ct);
    }
}
