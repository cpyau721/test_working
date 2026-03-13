using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("KlasifikasiJawatan", Schema = "Definisi")]
    public class Definisi_KlasifikasiJawatan: BaseClass
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(20)] public string Kod { get; set; }
        [Required, MaxLength(200)]        public string Klasifikasi { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
    }
}
