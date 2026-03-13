using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    public class Stok_ParasStokTahunan: BaseClass
    {
        [Key]
        public int Id { get; set; }

        // Foreign Key to the main Stock entity
        public int StokEntitiId { get; set; }
        [ForeignKey("StokEntitiId")] public Stok_StokEntiti? StokEntiti { get; set; }

        // The year this record applies to (e.g., 2024, 2025)
        public int Tahun { get; set; }

        // The stock level values for that specific year
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMinima { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMaximum { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ParasMohon { get; set; }

        // Optional: Store the calculation basis if needed (e.g., JumlahKeluaran from previous year)
        // [Column(TypeName = "decimal(18,2)")]
        // public decimal? PenggunaanTahunanSebelum { get; set; }

        // Optional: Flag to indicate if this is the current active setting for the year
        public bool IsCurrent { get; set; } = true;
    }
}
