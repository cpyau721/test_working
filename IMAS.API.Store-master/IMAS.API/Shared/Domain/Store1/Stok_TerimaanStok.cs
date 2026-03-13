using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("TerimaanStok", Schema = "Stok")]
    public class Stok_TerimaanStok : BaseClass
    {
        [Key] public int Id { get; set; }
        public Guid TerimaanStokGuid { get; set; } = Guid.NewGuid();
        [Required, MaxLength(50)] public string NoRujukan { get; set; }
        //public int UserId { get; set; }
        [Required, MaxLength(200)] public string NamaKakitangan { get; set; }
        public int JenisTerimaanId { get; set; }
        [ForeignKey("JenisTerimaanId")] public Definisi_JenisTerimaan JenisTerimaan { get; set; }
        [Required, MaxLength(200)] public string NamaPembekal { get; set; } //should reference from myfinancial
        public DateTime? TarikhLO { get; set; }
        [Required, MaxLength(50)] public string NoLO { get; set; }
        public DateTime? TarikhDO { get; set; }
        [Required, MaxLength(50)] public string NoDO { get; set; }
        public DateTime TarikhTerima { get; set; }
        [MaxLength(500)] public string MaklumatPengangkutan { get; set; }
        [MaxLength(1000)] public string Catatan { get; set; }
        public bool IsApprove { get; set; }
        public int StatusId { get; set; }
        public List<Stok_TerimaanStokDetail> TerimaanStokDetails { get; set; }
    }
}
