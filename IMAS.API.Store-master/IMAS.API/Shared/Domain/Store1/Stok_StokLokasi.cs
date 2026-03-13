using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IMAS.API.Shared.Domain.Store1
{
    [Table("StokLokasi", Schema = "Stok")]
    public class Stok_StokLokasi : BaseClass
    {
        [Key] public int Id { get; set; }
        public int? LokasiStorEntitiId { get; set; }
        public int? LokasiSeksyenId { get; set; }
        public int? LokasiBarisId { get; set; }
        public int? LokasiRakId { get; set; }
        public int? LokasiTingkatId { get; set; }
        public int? LokasiPetakId { get; set; }
        [ForeignKey("LokasiStorEntitiId")] public Stor_StorEntiti? StorEntiti { get; set; }
        [ForeignKey("LokasiSeksyenId")] public Definisi_LokasiSeksyen? Seksyen { get; set; }
        [ForeignKey("LokasiBarisId")] public Definisi_LokasiBaris? Baris { get; set; }
        [ForeignKey("LokasiRakId")] public Definisi_LokasiRak? Rak { get; set; }
        [ForeignKey("LokasiTingkatId")] public Definisi_LokasiTingkat? Tingkat { get; set; }
        [ForeignKey("LokasiPetakId")] public Definisi_LokasiPetak? Petak { get; set; }
        // Helper property to get full location code/description
        public string? KodLokasiPenuh =>
            $"{Seksyen?.Kod}{(Baris != null ? "-" + Baris.Kod : "")}" +
            $"{(Rak != null ? "-" + Rak.Kod : "")}{(Tingkat != null ? "-" + Tingkat.Kod : "")}" +
            $"{(Petak != null ? "-" + Petak.Kod : "")}";
        public string? KeteranganLokasiPenuh =>
            $"{Seksyen?.Keterangan}{(Baris != null ? ", " + Baris.Keterangan : "")}" +
            $"{(Rak != null ? ", " + Rak.Keterangan : "")}{(Tingkat != null ? ", " + Tingkat.Keterangan : "")}" +
            $"{(Petak != null ? ", " + Petak.Keterangan : "")}";
        //public int StatusId { get; set; }
        //
    }
}
