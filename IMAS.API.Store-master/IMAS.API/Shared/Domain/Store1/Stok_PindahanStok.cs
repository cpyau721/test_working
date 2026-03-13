using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("PindahanStok", Schema = "Stok")]
    public class Stok_PindahanStok : BaseClass
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string? Refno { get; set; }

        public DateTime TarikhMohon { get; set; }

        public int? PegMohonId { get; set; }

        public DateTime? TarikhSah { get; set; }

        public DateTime? TarikhLulus { get; set; }

        public int? StoreIdPemohon { get; set; }

        public int? StoreIdPengeluar { get; set; }

        public int? PegSahId { get; set; }

        public int? PegTerimaId { get; set; }

        public int? PeglulusId { get; set; }

        public DateTime? TarikhTerima { get; set; }

        [MaxLength(500)]
        public string? Catatan { get; set; }

        [MaxLength(500)]
        public string? CatatanPengeluar { get; set; }

        public int StatusId { get; set; }

        public int? StatusBungkus { get; set; }

        public bool IsActive { get; set; } = false;
        public List<Stok_PindahanStokDetail>? Details { get; set; } = new ();
        public List<Stok_PindahanBungkusan> Bungkusan { get; set; } = new();
    }
}