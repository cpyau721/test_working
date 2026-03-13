using IMAS.API.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("StokEntiti", Schema = "Stok")]
    public class Stok_StokEntiti : BaseClass
    {
        [Key] public int Id { get; set; }
        public int StokId { get; set; }
        [ForeignKey("StokId")] public Definisi_Stok? Stok { get; set; }
        public string Keterangan { get; set; }
        public int? StorEntitiId { get; set; }
        [ForeignKey("StorEntitiId")] public Stor_StorEntiti? StorEntiti { get; set; }
        public int? StokLokasiId { get; set; }
        [ForeignKey("StokLokasiId")] public Stok_StokLokasi? StokLokasi { get; set; }
        public bool IsActive { get; set; } = false;
        public int StatusId { get; set; }

        public int? StatusStokId { get; set; }
        [ForeignKey("StatusStokId")] public Definisi_StatusStok? StatusStok { get; set; }


        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMinima { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMaximum { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMohon { get; set; }

        //----------- Seksyen rekod stok --------------

        [Column(TypeName = "decimal(18,2)")]
        public decimal JumlahTerimaan { get; set; } = 0;
        [Column(TypeName = "decimal(18,2)")]
        public decimal JumlahKeluaran { get; set; } = 0;
        [Column(TypeName = "decimal(18,2)")]
        public decimal JumlahPelupusan { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal JumlahKehilangan { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal BakiAwal { get; set; } // Only stored at the beginning of the year or when the item is first added
        [Column(TypeName = "decimal(18,2)")]
        public decimal BakiSemasa { get; set; } // Updated after each approved transaction (terimaan, keluaran, pelupusan, kehilangan)

        //----------- Seksyen rekod stok --------------

        [Column(TypeName = "decimal(18,2)")]
        public decimal? HargaUnitAsal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? HargaUnitTerkini { get; set; }

        public DateTime? TarikhProduksi { get; set; }
        public DateTime? TarikhLuput { get; set; }

        // Calculated property for current stock (optional)
        //[NotMapped]
        //public decimal BakiSemasa => JumlahTerimaan - JumlahKeluaran;
    }
}
