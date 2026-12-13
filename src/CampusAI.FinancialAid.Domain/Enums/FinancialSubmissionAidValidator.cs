using CampusAI.FinancialAid.Domain.Entities.Submission;
using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Domain.Enums
{
    public static class FinancialSubmissionAidValidator
    {
        public static IReadOnlyList<string> Validate(SubmissionRequest request)
        {
            var errors = new List<string>();

            if (request.AidType == AidType.Other && string.IsNullOrWhiteSpace(request.OtherAidDescription))
                errors.Add("Description is required when requesting 'Other' assistance.");

            if (request.FamilyMembersCount is < 1 or > 25)
                errors.Add("Family members count must be a whole number between 1 and 25 including the applicant.");

            if (request.Father.MonthlySalary < 0 || request.Mother.MonthlySalary < 0)
                errors.Add("Father and mother monthly salaries must be 0 or greater.");

            if (string.IsNullOrWhiteSpace(request.Justification) || request.Justification.Trim().Length < 20)
                errors.Add("Justification must be at least 20 characters in the student's own words.");

            return errors;
        }
    }
}
