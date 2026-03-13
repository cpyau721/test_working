using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("JenisTerimaan", Schema = "Definisi")]
    public class Definisi_JenisTerimaan : BaseClass
    {
        [Key] public int Id { get; set; }
        public string Kod { get; set; }
        public string Keterangan { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }

    }
}
