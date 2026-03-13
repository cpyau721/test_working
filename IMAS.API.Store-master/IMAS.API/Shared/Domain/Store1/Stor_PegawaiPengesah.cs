using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("PegawaiPengesah", Schema = "Stor")]
    public class Stor_PegawaiPengesah : BaseClass
    {
        [Key] public int PegawaiPengesahId { get; set; }
        [Required, MaxLength(200)] public string Nama { get; set; }
        [Required, MaxLength(200)] public string Jawatan { get; set; }
        public string? NoKP { get; set; }
        public string? Emel { get; set; }
        public string? NoTelefon { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
    }
}
