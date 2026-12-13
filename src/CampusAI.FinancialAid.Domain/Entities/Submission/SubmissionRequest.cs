using CampusAI.FinancialAid.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace CampusAI.FinancialAid.Domain.Entities.Submission
{ 
    public sealed record SubmissionRequest
    (
        long Pidm,
        AidType AidType,
        RequestType RequestType,
        RequestStatus RequestStatus,
        OverallStatus OverallStatus,
        string? OtherAidDescription,
        int FamilyMembersCount,
        bool HasSiblingsAtHu,
        bool IsMoceRecipient,
        ParentInfo Father,
        ParentInfo Mother,
        string Justification,
        long? ExistingRequestId = null
    );
}
