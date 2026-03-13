using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    /// <summary>
    /// Pengeluaran Stok Detail / Stock Issuance Line Items
    /// </summary>
    [Table("KeluaranStokDetail", Schema = "Stok")]
    public class Keluaran_KeluaranStokDetail : BaseClass
    {
        [Key]
        public int Id { get; set; }

        public int KeluaranStokId { get; set; }
        [ForeignKey("KeluaranStokId")]
        public Keluaran_KeluaranStok? KeluaranStok { get; set; }

        public int StokEntitiId { get; set; }
        [ForeignKey("StokEntitiId")]
        public Stok_StokEntiti? StokEntiti { get; set; }

        public int? StoreId { get; set; }
        [ForeignKey("StoreId")]
        public Stor_StorEntiti? Store { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal KuantitiMinta { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KuantitiLulus { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KuantitiTerima { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BakiSemasa { get; set; }

        [MaxLength(50)]
        public string? MeasurementCode { get; set; }

        [MaxLength(500)]
        public string? Catatan { get; set; }

        [MaxLength(500)]
        public string? CatatanPengeluar { get; set; }

        public int? Status { get; set; }
    }
}
