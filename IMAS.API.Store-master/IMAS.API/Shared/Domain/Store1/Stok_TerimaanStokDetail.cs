using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("TerimaanStokDetail", Schema = "Stok")]
    public class Stok_TerimaanStokDetail: BaseClass
    {
        public int Id { get; set; }
        public Guid TerimaanStokDetailGuid { get; set; }
        public int TerimaanStokId { get; set; }
        [ForeignKey("TerimaanStokId")] public Stok_TerimaanStok? TerimaanStok { get; set; }
        public int StokEntitiId { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal KuantitiLO { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal KuantitiDO { get; set; }
        [ForeignKey("StokEntitiId")] public Stok_StokEntiti? StokEntiti { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal Kuantiti { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal HargaPerUnit { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal JumlahHarga { get; set; }
    }
}
