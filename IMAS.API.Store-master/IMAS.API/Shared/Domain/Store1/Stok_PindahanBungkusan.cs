using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("PindahanBungkusan", Schema = "Stok")]
    public class Stok_PindahanBungkusan : BaseClass
    {
        [Key]
        public int Id { get; set; }

        public string Refno { get; set; }
        public int? PindahanStokId { get; set; }

        [ForeignKey("PindahanStokId")]
        public Stok_PindahanStok? PindahanStok { get; set; }

        public int? RefNoStor { get; set; }

        public DateTime TarikhMohon { get; set; }

        public int? PegMohonId { get; set; }

        public string StorMohon { get; set; }

        public string StorPengeluar { get; set; }

        public int? PegPeriksaId { get; set; }

        public DateTime? TarikhPeriksa { get; set; }

        public int? PegBungkusId { get; set; }

        public DateTime? TarikhBungkus { get; set; }

        public int? PegTerimaId { get; set; }

        public DateTime? TarikhTerima { get; set; }

        public string? Catatan { get; set; }

        public int StatusId { get; set; }

        public bool IsActive { get; set; }

        public List<Stok_PindahanBungkusanDetail> Details { get; set; } = new();
    }
}