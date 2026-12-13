using CampusAI.FinancialAid.Application.Abstractions.Persistence.Submission;
using CampusAI.FinancialAid.Domain.Entities.Submission;
using CampusAI.FinancialAid.Domain.Enums;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.ComponentModel;

namespace CampusAI.FinancialAid.Agents.Submission;

internal sealed class FinancialAidSubmissionTools(
    IFinancialAidSubmissionRepository submissionRepository,
    long pidm,
    string sessionId,
    CancellationToken cancellationToken)
{
    public AITool[] CreateTools() =>
    [
        AIFunctionFactory.Create(
            (
                [Description("Cash, Laptop, or Other")]
                string aidType,
                string? otherDescription,
                int familyMembers,
                bool siblingsAtHu,
                bool moceRecipient,
                string fatherFullName,
                string fatherRelationship,
                string fatherMobileNumber,
                decimal fatherSalary,
                string motherFullName,
                string motherRelationship,
                string motherMobileNumber,
                decimal motherSalary,
                string justification,
                string? fatherNationality = null,
                string? fatherWorkplace = null,
                string? fatherJobRole = null,
                string? fatherHomePhone = null,
                string? motherNationality = null,
                string? motherWorkplace = null,
                string? motherJobRole = null,
                string? motherHomePhone = null) =>
                PrepareRequestAsync(
                    aidType,
                    otherDescription,
                    familyMembers,
                    siblingsAtHu,
                    moceRecipient,
                    fatherFullName,
                    fatherRelationship,
                    fatherMobileNumber,
                    fatherSalary,
                    fatherNationality,
                    fatherWorkplace,
                    fatherJobRole,
                    fatherHomePhone,
                    motherFullName,
                    motherRelationship,
                    motherMobileNumber,
                    motherSalary,
                    motherNationality,
                    motherWorkplace,
                    motherJobRole,
                    motherHomePhone,
                    justification),
            name: "prepare_request",
            description:
                "Collect, validate and prepare the financial aid request. " +
                "Save it as a draft and present the complete summary. " +
                "Ask the student whether they want to save the draft or submit the request."),
        AIFunctionFactory.Create(
            () => SaveDraftAsync(),
            name: "save_draft",
            description:
                "Save the prepared financial aid request as a draft. " +
                "Invoke only when the student explicitly chooses Save Draft."),
        AIFunctionFactory.Create(
            () => SubmitRequestAsync(),
            name: "submit_request",
            description:
                "Submit the prepared financial aid request and enqueue the approval workflow. " +
                "Invoke ONLY after the student explicitly confirms submission.")
    ];

    private async Task<object> PrepareRequestAsync(
        string aidTypeRaw,
        string? otherDescription,
        int familyMembers,
        bool siblingsAtHu,
        bool moceRecipient,
        string fatherFullName,
        string fatherRelationship,
        string fatherMobileNumber,
        decimal fatherSalary,
        string? fatherNationality,
        string? fatherWorkplace,
        string? fatherJobRole,
        string? fatherHomePhone,
        string motherFullName,
        string motherRelationship,
        string motherMobileNumber,
        decimal motherSalary,
        string? motherNationality,
        string? motherWorkplace,
        string? motherJobRole,
        string? motherHomePhone,
        string justification)
    {
        if (!Enum.TryParse<AidType>(aidTypeRaw, ignoreCase: true, out var aidType))
        {
            return new
            {
                ok = false,
                errors = new[] { "Assistance type must be Cash, Laptop, or Other." }
            };
        }

        var existingDraft = await submissionRepository.GetPreparedDraftAsync(
            sessionId,
            pidm,
            cancellationToken);

        if (existingDraft is null &&
            await submissionRepository.HasOpenRequestAsync(pidm, cancellationToken))
        {
            return new
            {
                ok = false,
                errors = new[]
                {
                    "You already have an active financial aid request. Please check its status instead."
                }
            };
        }

        var request = new SubmissionRequest(
            Pidm: pidm,
            RequestType: RequestType.Draft,
            RequestStatus: RequestStatus.Draft,
            OverallStatus: OverallStatus.Pending,
            AidType: aidType,
            OtherAidDescription: otherDescription,
            FamilyMembersCount: familyMembers,
            HasSiblingsAtHu: siblingsAtHu,
            IsMoceRecipient: moceRecipient,
            Father: new ParentInfo(
                FullName: fatherFullName,
                Relationship: fatherRelationship,
                MobileNumber: fatherMobileNumber,
                Nationality: fatherNationality ?? string.Empty,
                MonthlySalary: fatherSalary,
                HomePhone: fatherHomePhone,
                Workplace: fatherWorkplace,
                JobRole: fatherJobRole),
            Mother: new ParentInfo(
                FullName: motherFullName,
                Relationship: motherRelationship,
                MobileNumber: motherMobileNumber,
                Nationality: motherNationality ?? string.Empty,
                MonthlySalary: motherSalary,
                HomePhone: motherHomePhone,
                Workplace: motherWorkplace,
                JobRole: motherJobRole),
            Justification: justification,
            ExistingRequestId: existingDraft?.ExistingRequestId);

        var validationErrors = FinancialSubmissionAidValidator.Validate(request);
        if (validationErrors.Count > 0)
        {
            return new { ok = false, errors = validationErrors };
        }

        await submissionRepository.SaveDraftAsync(
            sessionId,
            pidm,
            request,
            cancellationToken);

        return new
        {
            ok = true,
            message = "Financial aid request validated and prepared successfully.",
            request,
            nextAction =
                "Present the complete request summary and ask the student whether they want to save the draft or submit the request."
        };
    }

    private async Task<object> SaveDraftAsync()
    {
        var draft = await submissionRepository.GetPreparedDraftAsync(
            sessionId,
            pidm,
            cancellationToken);

        if (draft is null)
        {
            return new
            {
                ok = false,
                error = "No prepared financial aid request was found."
            };
        }

        var updatedDraft = draft with
        {
            RequestType = RequestType.Draft,
            RequestStatus = RequestStatus.Draft,
            OverallStatus = OverallStatus.Pending
        };

        await submissionRepository.SaveDraftAsync(
            sessionId,
            pidm,
            updatedDraft,
            cancellationToken);

        return new
        {
            ok = true,
            requestId = updatedDraft.ExistingRequestId,
            requestType = nameof(RequestType.Draft),
            status = nameof(RequestStatus.Draft),
            overallStatus = nameof(OverallStatus.Pending),
            message = "Your financial aid request has been successfully saved as a draft."
        };
    }

    private async Task<object> SubmitRequestAsync()
    {
        var draft = await submissionRepository.GetPreparedDraftAsync(
            sessionId,
            pidm,
            cancellationToken);

        if (draft is null)
        {
            return new
            {
                ok = false,
                error = "No prepared financial aid request was found. Please prepare your request first."
            };
        }

        if (await submissionRepository.HasOpenRequestAsync(pidm, cancellationToken))
        {
            return new
            {
                ok = false,
                error = "You already have an active financial aid request."
            };
        }

        var validationErrors = FinancialSubmissionAidValidator.Validate(draft);
        if (validationErrors.Count > 0)
        {
            return new { ok = false, errors = validationErrors };
        }

        var submission = draft with
        {
            Pidm = pidm,
            RequestType = RequestType.Submission,
            RequestStatus = RequestStatus.Submitted,
            OverallStatus = OverallStatus.Pending
        };

        var requestId = await submissionRepository.SubmitRequestAndEnqueueWorkflowAsync(
            sessionId,
            submission,
            pidm,
            cancellationToken);

        return new
        {
            ok = true,
            requestId,
            requestType = nameof(RequestType.Submission),
            status = nameof(RequestStatus.Submitted),
            overallStatus = nameof(OverallStatus.Pending),
            message =
                $"Your financial aid request #{requestId} has been successfully submitted and is pending Campus Life Officer review."
        };
    }
}
