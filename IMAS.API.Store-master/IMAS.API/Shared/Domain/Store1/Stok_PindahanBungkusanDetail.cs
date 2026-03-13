using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("PindahanBungkusanDetail", Schema = "Stok")]
    public class Stok_PindahanBungkusanDetail : BaseClass
    {
        [Key]
        public int Id { get; set; }

        public string? Refno { get; set; }

        public int PindahanBungkusanId { get; set; }

        [ForeignKey("PindahanBungkusanId")]
        public required Stok_PindahanBungkusan PindahanBungkusan { get; set; }

        public int StoreId { get; set; }

        public decimal? KuantitiDiBungkus { get; set; }

        public string? MaklumatPembungkusan { get; set; }

        public string? MaklumatPenghantaran { get; set; }

        public string? Catatan { get; set; }

        public int Status { get; set; }
    }
}