using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    public class ApprovalLog: BaseClass
    {
        public int Id { get; set; }
        public int EntityTypeId { get; set; }
        public int EntityId { get; set; } // Id of the record linked to entity type/table
        public StatusTypeEnum ActionType { get; set; }
        public string? Comments { get; set; }
    }

}
