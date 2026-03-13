using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("KlasifikasiStok", Schema = "Definisi")]
    public class Definisi_KlasifikasiStok: BaseClass
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(20)] public string Kod { get; set; }
        [Required, MaxLength(200)] public string Klasifikasi { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
    }
}
