using System;
using System.Collections.Generic;
using System.Text;

namespace CampusAI.FinancialAid.Domain.Entities.Submission
{
    public sealed record ParentInfo(
      string FullName,
    string Relationship,
    string MobileNumber,
    string Nationality,
    decimal MonthlySalary,
    string? HomePhone = null,
    string? Workplace = null,
    string? JobRole = null);
}
