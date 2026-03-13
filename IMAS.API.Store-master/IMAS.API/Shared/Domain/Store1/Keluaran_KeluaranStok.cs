using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    /// <summary>
    /// Pengeluaran Stok / Stock Issuance - Header
    /// </summary>
    [Table("KeluaranStok", Schema = "Stok")]
    public class Keluaran_KeluaranStok : BaseClass
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string NoRujukan { get; set; } = string.Empty; //refno

        public DateTime TarikhMohon { get; set; }

        public DateTime? VerifyDate { get; set; }

        public DateTime? ApproveDate { get; set; }

        public DateTime? TarikhAmbil { get; set; }

        public int? PemohonId { get; set; }

        [Required, MaxLength(200)]
        public string NamaPemohon { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Jabatan { get; set; }

        [MaxLength(200)]
        public string? Jawatan { get; set; }

        public int? StorEntitiPemohonId { get; set; }
        [ForeignKey("StorEntitiPemohonId")]
        public Stor_StorEntiti? StorEntitiPemohon { get; set; }

        public int StorEntitiId { get; set; }
        [ForeignKey("StorEntitiId")]
        public Stor_StorEntiti? StorEntiti { get; set; }

        [MaxLength(200)]
        public string? VerifyBy { get; set; }

        [MaxLength(1000)]
        public string? CatatanPengeluar { get; set; }

        public int? PenerimaId { get; set; }

        [MaxLength(200)]
        public string? NamaPenerima { get; set; }

        public DateTime? TarikhTerima { get; set; }

        public bool? StatusBungkus { get; set; }

        [MaxLength(1000)]
        public string? TujuanCatatan { get; set; }

        public int StatusId { get; set; }

        public bool IsActive { get; set; } = false;

        public ICollection<Keluaran_KeluaranStokDetail> Details { get; set; } = new List<Keluaran_KeluaranStokDetail>();
    }
}
