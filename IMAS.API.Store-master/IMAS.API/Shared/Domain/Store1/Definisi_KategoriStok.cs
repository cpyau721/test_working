using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("KategoriStok", Schema = "Definisi")]
    public class Definisi_KategoriStok: BaseClass
    {

        [Key] public int Id { get; set; }
        // NEW: FK property (int) referencing Definisi_KlasifikasiStok.Id
        public int KlasifikasiStokId { get; set; }
        public Definisi_KlasifikasiStok KlasifikasiStok { get; set; }
        [Required]
        [MaxLength(20)]
        public string KodSub { get; set; }
        [Required]
        [MaxLength(200)]
        public string Keterangan { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
    }
}
