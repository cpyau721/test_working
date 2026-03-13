using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("Stok", Schema = "Definisi")]
    public class Definisi_Stok : BaseClass
    {
        [Key] public int Id { get; set; }
        public int KategoriStokId { get; set; }
        [ForeignKey("KategoriStokId")] public Definisi_KategoriStok KategoriStok { get; set; }

        [Required, MaxLength(50)]
        public string KodStok { get; set; }
        [Required, MaxLength(200)] public string Nama { get; set; }
        [MaxLength(500)] public string Keterangan { get; set; }
        public string? ImageFilename { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
         
    }
}
