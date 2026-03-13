using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("PindahanStokDetail", Schema = "Stok")]
    public class Stok_PindahanStokDetail : BaseClass
    {
        [Key]
        public int Id { get; set; }

        public string? Refno { get; set; }

        public int PindahanStokId { get; set; }
        [ForeignKey("PindahanStokId")]
        public required Stok_PindahanStok PindahanStok { get; set; }

        public int StokEntitiId { get; set; }
        
        [ForeignKey("StokEntitiId")]
        public  Stok_StokEntiti? StokEntiti { get; set; }

        public int? StoreId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KuantitiMohon { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KuantitiTerima { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? KuantitiLulus { get; set; }

        public string? MeasurementCode { get; set; }

        public int Status { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BakiSemasa { get; set; }

        public string? Catatan { get; set; }
    }
}