using IMAS.API.Shared.Domain.Store1;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Shared.Infrastructure.Persistence
{
    public class MyStoreDbContext : DbContext
    {
        public MyStoreDbContext(DbContextOptions<MyStoreDbContext> options) : base(options)
        {
        }

        public DbSet<ApprovalLog> ApprovalLogs { get; set; } // PAPS.ApprovalLog

        //PAPS.PS.01 - Direktori Definisi
        public DbSet<Definisi_KategoriStor> KategoriStor { get; set; } // Definisi.KategoriStor
        public DbSet<Definisi_KlasifikasiStok> KlasifikasiStok { get; set; } // Definisi.KlasifikasiStok
        public DbSet<Definisi_KlasifikasiJawatan> KlasifikasiJawatan { get; set; } //Definisi.KumpulanPengesahanLantikan
        public DbSet<Definisi_JenisPeruntukan> JenisPeruntukan { get; set; } //Definisi.JenisPeruntukan
        public DbSet<Definisi_UnitUkuran> UnitUkuran { get; set; } //Definisi.UnitUkuran
        public DbSet<Definisi_KategoriStok> KategoriStok { get; set; } //Definisi.KategoriStok
        public DbSet<Definisi_StatusStok> StatusStok { get; set; } // Definisi.StatusStok
        public DbSet<Definisi_JenisTerimaan> JenisTerimaan { get; set; } // Definisi.JenisTerimaan
        public DbSet<Definisi_Stok> Stok { get; set; } // Definisi.Stok

        //Lokasi
        public DbSet<Definisi_LokasiSeksyen> LokasiSeksyen { get; set; } // Definisi.LokasiSeksyen
        public DbSet<Definisi_LokasiBaris> LokasiBaris { get; set; } // Definisi.LokasiBaris
        public DbSet<Definisi_LokasiRak> LokasiRak { get; set; } // Definisi.LokasiRak
        public DbSet<Definisi_LokasiTingkat> LokasiTingkat { get; set; } // Definisi.LokasiTingkat
        public DbSet<Definisi_LokasiPetak> LokasiPetak { get; set; } // Definisi.LokasiPetak

        //PAPS.PS.02 - Maklumat Stor 
        public DbSet<Stor_StorEntiti> StorEntiti { get; set; } // Stor.StorEntiti
        //public DbSet<Stor_PegawaiStor> PegawaiStor { get; set; } // Stor.PegawaiStor
        //public DbSet<Stor_PegawaiPengesah> PegawaiPengesah { get; set; } // Stor.PegawaiPengesah
        //public DbSet<Stor_PegawaiPelulus> PegawaiPelulus { get; set; } // Stor.PegawaiPelulus

        //PAPS.PS.03 - Maklumat Stok
        public DbSet<Stok_StokEntiti> StokEntiti { get; set; } // Stok.StokEntiti
        public DbSet<Stok_StokLokasi> StokLokasi { get; set; } // Stok.StokLokasi


        //PAPS.PS.04 - Penerimaan Stok
        public DbSet<Stok_TerimaanStok> TerimaanStok { get; set; } //Stok_TerimaanStok
        public DbSet<Stok_TerimaanStokDetail> TerimaanStokDetail { get; set; }

        //PAPS.PS.05 - Pengeluaran Stok
        public DbSet<Keluaran_KeluaranStok> KeluaranStok { get; set; } // Keluaran.KeluaranStok
        public DbSet<Keluaran_KeluaranStokDetail> KeluaranStokDetail { get; set; } // Keluaran.KeluaranStokDetail

        //PAPS.PS.07 - Pembungkusan, Penghantaran Dan Pindahan Stok
        public DbSet<Stok_PindahanStok> PindahanStok => Set<Stok_PindahanStok>();
        public DbSet<Stok_PindahanStokDetail> PindahanStokDetail => Set<Stok_PindahanStokDetail>();

        public DbSet<Stok_PindahanBungkusan> PindahanBungkusan => Set<Stok_PindahanBungkusan>();
        public DbSet<Stok_PindahanBungkusanDetail> PindahanBungkusanDetail => Set<Stok_PindahanBungkusanDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Approval Log
            modelBuilder.Entity<ApprovalLog>(entity =>
            {
                entity.HasIndex(l => new { l.EntityTypeId, l.EntityId });
            });

            modelBuilder.Entity<Definisi_KategoriStor>(entity =>
            {
                // Define unique constraint on Kod
                entity.HasIndex(e => e.Kod)
                            .IsUnique()
                            .HasDatabaseName("UX_KategoriStor_Kod");
            });

            modelBuilder.Entity<Definisi_KlasifikasiJawatan>(entity =>
            {
                // Define unique constraint on Kod
                entity.HasIndex(e => e.Kod)
                            .IsUnique()
                            .HasDatabaseName("UX_KlasifikasiJawatan_Kod");
            });

            modelBuilder.Entity<Definisi_JenisPeruntukan>(entity =>
            {
                // Define unique constraint on Kod
                entity.HasIndex(e => e.Kod)
                            .IsUnique()
                            .HasDatabaseName("UX_JenisPeruntukan_Kod");
            });

            modelBuilder.Entity<Definisi_UnitUkuran>(entity =>
            {
                // Define unique constraint on Kod
                entity.HasIndex(e => e.Kod)
                            .IsUnique()
                            .HasDatabaseName("UX_UnitUkuran_Kod");
            });

            modelBuilder.Entity<Definisi_KlasifikasiStok>(entity =>
            {
                // Define unique constraint on Kod
                entity.HasIndex(e => e.Kod)
                            .IsUnique()
                            .HasDatabaseName("UX_KlasifikasiStok_Kod");
            });

            modelBuilder.Entity<Definisi_KategoriStok>(entity =>
            {
                // Define unique constraint on (KlasifikasiStokId, KodSub)
                entity.HasIndex(e => new { e.KlasifikasiStokId, e.KodSub })
                       .IsUnique()
                       .HasDatabaseName("UX_Kategori_Klasifikasi_KodSub");

                // Configure relationships to avoid cascade delete cycles
                entity.HasOne(e => e.KlasifikasiStok)
                      .WithMany()
                      .HasForeignKey(e => e.KlasifikasiStokId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // Configure Definisi_Stok relationships to avoid cascade delete cycles
            modelBuilder.Entity<Definisi_Stok>(entity =>
            {
                entity.HasOne(e => e.KategoriStok)
                      .WithMany()
                      .HasForeignKey(e => e.KategoriStokId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // Configure Stor_StorEntiti relationships to avoid cascade delete cycles
            modelBuilder.Entity<Stor_StorEntiti>(entity =>
            {
                entity.HasOne(e => e.KategoriStor)
                      .WithMany()
                      .HasForeignKey(e => e.KategoriStorId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

        }
    }
}
