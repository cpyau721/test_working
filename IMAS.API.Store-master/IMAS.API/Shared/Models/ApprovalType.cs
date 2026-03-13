using System.ComponentModel;

namespace IMAS.API.Shared.Models
{
    public class ApprovalType
    {
    }

    public enum StatusTypeEnum
    {
        [Description("Draf")]
        Draft = 1,

        [Description("Dalam semakan")]
        PendingReview = 2,

        [Description("Semakan berjaya")]
        Reviewed = 3,

        [Description("Dalam kelulusan")]
        InApproval = 4,

        [Description("Lulus")]
        Approved = 5,

        [Description("Ditolak")]
        Rejected = 6,

        [Description("Kemaskini")]
        Update = 7,

        [Description("Dalam kelulusan pemadaman")]
        PendingDelete = 8,

        [Description("Dipadam")]
        Deleted = 9,

        [Description("KemaskiniSelepasKelulusan")]
        UpdateAfterApproval = 10
    }
}
