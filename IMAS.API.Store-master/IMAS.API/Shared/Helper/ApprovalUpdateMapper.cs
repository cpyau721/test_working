using Azure.Core;
using IMAS.API.Shared.Models;

namespace IMAS.API.Shared.Helper
{
    public static class ApprovalUpdateMapper
    {
        public static (int StatusId, StatusTypeEnum ActionType, bool IsActive) UpdateStatus(int? jenisKelulusan)
        {
            switch (jenisKelulusan)
            {
                case 2:
                    return ((int)StatusTypeEnum.PendingReview, StatusTypeEnum.PendingReview, false);
                case 3:
                    return ((int)StatusTypeEnum.Reviewed, StatusTypeEnum.Reviewed, false);
                case 4:
                    return ((int)StatusTypeEnum.InApproval, StatusTypeEnum.InApproval, false);
                case 5:
                    return ((int)StatusTypeEnum.Approved, StatusTypeEnum.Approved, true);
                case 6:
                    return ((int)StatusTypeEnum.Rejected, StatusTypeEnum.Rejected, false);
                case 7:
                    return ((int)StatusTypeEnum.Update, StatusTypeEnum.Update, false);
                default:
                    // Return default values for no change
                    return (1, StatusTypeEnum.Draft, false);
            }
        }

        public static (int StatusId, StatusTypeEnum ActionType, bool IsActive) DeleteStatus(int? jenisKelulusan)
        {
            switch (jenisKelulusan)
            {
                case 8:
                    return ((int)StatusTypeEnum.PendingDelete, StatusTypeEnum.PendingDelete, false);
                case 9:
                    return ((int)StatusTypeEnum.Deleted, StatusTypeEnum.Deleted, false);
                default:
                    // Return default values for no change
                    return (0, 0, false);
            }

        }
    }
}
