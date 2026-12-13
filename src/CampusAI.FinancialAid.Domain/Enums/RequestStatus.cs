
namespace CampusAI.FinancialAid.Domain.Enums
{
    public enum RequestStatus
    {
        Draft = 1,
        Submitted = 2,
        Reverted = 3,
        Rejected = 4,
        ApprovedByCampusLifeOfficer = 5,
        ApprovedByOther = 6,
        Approved = 7
    }
    public enum OverallStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3        
    }
}
