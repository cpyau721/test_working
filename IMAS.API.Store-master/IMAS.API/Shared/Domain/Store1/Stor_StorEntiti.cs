using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("StorEntiti", Schema = "Stor")]
    public class Stor_StorEntiti: BaseClass
    {
        [Key] public int StorEntitiId { get; set; }
        public int KategoriStorId { get; set; } //Jenis Stor tied to Definisi_KategoriStor
        [ForeignKey("KategoriStorId")] public Definisi_KategoriStor KategoriStor { get; set; }
        [Required, MaxLength(20)] public string Kod { get; set; } //can be auto generate later
        [Required, MaxLength(200)] public string Nama { get; set; }
        public string? Lokasi { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Address3 { get; set; }
        public string? Bandar { get; set; }
        public string? Poskod { get; set; }
        public string? Negeri { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }
    }
}
