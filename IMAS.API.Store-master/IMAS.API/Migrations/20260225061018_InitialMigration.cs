using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IMAS.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Definisi");

            migrationBuilder.EnsureSchema(
                name: "Stok");

            migrationBuilder.EnsureSchema(
                name: "Stor");

            migrationBuilder.CreateTable(
                name: "ApprovalLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityTypeId = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JenisPeruntukan",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JenisPeruntukan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JenisTerimaan",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JenisTerimaan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KategoriStor",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategoriStor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KlasifikasiJawatan",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Klasifikasi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlasifikasiJawatan", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KlasifikasiStok",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Klasifikasi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlasifikasiStok", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LokasiBaris",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LokasiBaris", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LokasiPetak",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LokasiPetak", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LokasiRak",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LokasiRak", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LokasiSeksyen",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LokasiSeksyen", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LokasiTingkat",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LokasiTingkat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StatusStok",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusStok", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnitUkuran",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnitUkuran", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TerimaanStok",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerimaanStokGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoRujukan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NamaKakitangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    JenisTerimaanId = table.Column<int>(type: "int", nullable: false),
                    NamaPembekal = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TarikhLO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoLO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TarikhDO = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoDO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TarikhTerima = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaklumatPengangkutan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Catatan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsApprove = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerimaanStok", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerimaanStok_JenisTerimaan_JenisTerimaanId",
                        column: x => x.JenisTerimaanId,
                        principalSchema: "Definisi",
                        principalTable: "JenisTerimaan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StorEntiti",
                schema: "Stor",
                columns: table => new
                {
                    StorEntitiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriStorId = table.Column<int>(type: "int", nullable: false),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Lokasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bandar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Poskod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Negeri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorEntiti", x => x.StorEntitiId);
                    table.ForeignKey(
                        name: "FK_StorEntiti_KategoriStor_KategoriStorId",
                        column: x => x.KategoriStorId,
                        principalSchema: "Definisi",
                        principalTable: "KategoriStor",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KategoriStok",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KlasifikasiStokId = table.Column<int>(type: "int", nullable: false),
                    KodSub = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KategoriStok", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KategoriStok_KlasifikasiStok_KlasifikasiStokId",
                        column: x => x.KlasifikasiStokId,
                        principalSchema: "Definisi",
                        principalTable: "KlasifikasiStok",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "KeluaranStok",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoRujukan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TarikhMohon = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VerifyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApproveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TarikhAmbil = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PemohonId = table.Column<int>(type: "int", nullable: true),
                    NamaPemohon = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Jabatan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Jawatan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StorEntitiPemohonId = table.Column<int>(type: "int", nullable: true),
                    StorEntitiId = table.Column<int>(type: "int", nullable: false),
                    VerifyBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CatatanPengeluar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PenerimaId = table.Column<int>(type: "int", nullable: true),
                    NamaPenerima = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TarikhTerima = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusBungkus = table.Column<bool>(type: "bit", nullable: true),
                    TujuanCatatan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeluaranStok", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KeluaranStok_StorEntiti_StorEntitiId",
                        column: x => x.StorEntitiId,
                        principalSchema: "Stor",
                        principalTable: "StorEntiti",
                        principalColumn: "StorEntitiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KeluaranStok_StorEntiti_StorEntitiPemohonId",
                        column: x => x.StorEntitiPemohonId,
                        principalSchema: "Stor",
                        principalTable: "StorEntiti",
                        principalColumn: "StorEntitiId");
                });

            migrationBuilder.CreateTable(
                name: "StokLokasi",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LokasiStorEntitiId = table.Column<int>(type: "int", nullable: true),
                    LokasiSeksyenId = table.Column<int>(type: "int", nullable: true),
                    LokasiBarisId = table.Column<int>(type: "int", nullable: true),
                    LokasiRakId = table.Column<int>(type: "int", nullable: true),
                    LokasiTingkatId = table.Column<int>(type: "int", nullable: true),
                    LokasiPetakId = table.Column<int>(type: "int", nullable: true),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StokLokasi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StokLokasi_LokasiBaris_LokasiBarisId",
                        column: x => x.LokasiBarisId,
                        principalSchema: "Definisi",
                        principalTable: "LokasiBaris",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokLokasi_LokasiPetak_LokasiPetakId",
                        column: x => x.LokasiPetakId,
                        principalSchema: "Definisi",
                        principalTable: "LokasiPetak",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokLokasi_LokasiRak_LokasiRakId",
                        column: x => x.LokasiRakId,
                        principalSchema: "Definisi",
                        principalTable: "LokasiRak",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokLokasi_LokasiSeksyen_LokasiSeksyenId",
                        column: x => x.LokasiSeksyenId,
                        principalSchema: "Definisi",
                        principalTable: "LokasiSeksyen",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokLokasi_LokasiTingkat_LokasiTingkatId",
                        column: x => x.LokasiTingkatId,
                        principalSchema: "Definisi",
                        principalTable: "LokasiTingkat",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokLokasi_StorEntiti_LokasiStorEntitiId",
                        column: x => x.LokasiStorEntitiId,
                        principalSchema: "Stor",
                        principalTable: "StorEntiti",
                        principalColumn: "StorEntitiId");
                });

            migrationBuilder.CreateTable(
                name: "Stok",
                schema: "Definisi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriStokId = table.Column<int>(type: "int", nullable: false),
                    KodStok = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImageFilename = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stok", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stok_KategoriStok_KategoriStokId",
                        column: x => x.KategoriStokId,
                        principalSchema: "Definisi",
                        principalTable: "KategoriStok",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StokEntiti",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StokId = table.Column<int>(type: "int", nullable: false),
                    Keterangan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StorEntitiId = table.Column<int>(type: "int", nullable: true),
                    StokLokasiId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StatusStokId = table.Column<int>(type: "int", nullable: true),
                    ParasMinima = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ParasMaximum = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ParasMohon = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    JumlahTerimaan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JumlahKeluaran = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JumlahPelupusan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JumlahKehilangan = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BakiAwal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BakiSemasa = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HargaUnitAsal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    HargaUnitTerkini = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TarikhProduksi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TarikhLuput = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StokEntiti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StokEntiti_StatusStok_StatusStokId",
                        column: x => x.StatusStokId,
                        principalSchema: "Definisi",
                        principalTable: "StatusStok",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokEntiti_StokLokasi_StokLokasiId",
                        column: x => x.StokLokasiId,
                        principalSchema: "Stok",
                        principalTable: "StokLokasi",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StokEntiti_Stok_StokId",
                        column: x => x.StokId,
                        principalSchema: "Definisi",
                        principalTable: "Stok",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StokEntiti_StorEntiti_StorEntitiId",
                        column: x => x.StorEntitiId,
                        principalSchema: "Stor",
                        principalTable: "StorEntiti",
                        principalColumn: "StorEntitiId");
                });

            migrationBuilder.CreateTable(
                name: "KeluaranStokDetail",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KeluaranStokId = table.Column<int>(type: "int", nullable: false),
                    StokEntitiId = table.Column<int>(type: "int", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: true),
                    KuantitiMinta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KuantitiLulus = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    KuantitiTerima = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BakiSemasa = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MeasurementCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Catatan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CatatanPengeluar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KeluaranStokDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_KeluaranStokDetail_KeluaranStok_KeluaranStokId",
                        column: x => x.KeluaranStokId,
                        principalSchema: "Stok",
                        principalTable: "KeluaranStok",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KeluaranStokDetail_StokEntiti_StokEntitiId",
                        column: x => x.StokEntitiId,
                        principalSchema: "Stok",
                        principalTable: "StokEntiti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_KeluaranStokDetail_StorEntiti_StoreId",
                        column: x => x.StoreId,
                        principalSchema: "Stor",
                        principalTable: "StorEntiti",
                        principalColumn: "StorEntitiId");
                });

            migrationBuilder.CreateTable(
                name: "TerimaanStokDetail",
                schema: "Stok",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerimaanStokDetailGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TerimaanStokId = table.Column<int>(type: "int", nullable: false),
                    StokEntitiId = table.Column<int>(type: "int", nullable: false),
                    KuantitiLO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KuantitiDO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Kuantiti = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HargaPerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    JumlahHarga = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ISDELETED = table.Column<bool>(type: "bit", nullable: false),
                    SYSUSERCREATED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATECREATED = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SYSUSERMODIFIED = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SYSDATEMODIFIED = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerimaanStokDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerimaanStokDetail_StokEntiti_StokEntitiId",
                        column: x => x.StokEntitiId,
                        principalSchema: "Stok",
                        principalTable: "StokEntiti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TerimaanStokDetail_TerimaanStok_TerimaanStokId",
                        column: x => x.TerimaanStokId,
                        principalSchema: "Stok",
                        principalTable: "TerimaanStok",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalLogs_EntityTypeId_EntityId",
                table: "ApprovalLogs",
                columns: new[] { "EntityTypeId", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "UX_JenisPeruntukan_Kod",
                schema: "Definisi",
                table: "JenisPeruntukan",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Kategori_Klasifikasi_KodSub",
                schema: "Definisi",
                table: "KategoriStok",
                columns: new[] { "KlasifikasiStokId", "KodSub" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_KategoriStor_Kod",
                schema: "Definisi",
                table: "KategoriStor",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KeluaranStok_StorEntitiId",
                schema: "Stok",
                table: "KeluaranStok",
                column: "StorEntitiId");

            migrationBuilder.CreateIndex(
                name: "IX_KeluaranStok_StorEntitiPemohonId",
                schema: "Stok",
                table: "KeluaranStok",
                column: "StorEntitiPemohonId");

            migrationBuilder.CreateIndex(
                name: "IX_KeluaranStokDetail_KeluaranStokId",
                schema: "Stok",
                table: "KeluaranStokDetail",
                column: "KeluaranStokId");

            migrationBuilder.CreateIndex(
                name: "IX_KeluaranStokDetail_StokEntitiId",
                schema: "Stok",
                table: "KeluaranStokDetail",
                column: "StokEntitiId");

            migrationBuilder.CreateIndex(
                name: "IX_KeluaranStokDetail_StoreId",
                schema: "Stok",
                table: "KeluaranStokDetail",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "UX_KlasifikasiJawatan_Kod",
                schema: "Definisi",
                table: "KlasifikasiJawatan",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_KlasifikasiStok_Kod",
                schema: "Definisi",
                table: "KlasifikasiStok",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stok_KategoriStokId",
                schema: "Definisi",
                table: "Stok",
                column: "KategoriStokId");

            migrationBuilder.CreateIndex(
                name: "IX_StokEntiti_StatusStokId",
                schema: "Stok",
                table: "StokEntiti",
                column: "StatusStokId");

            migrationBuilder.CreateIndex(
                name: "IX_StokEntiti_StokId",
                schema: "Stok",
                table: "StokEntiti",
                column: "StokId");

            migrationBuilder.CreateIndex(
                name: "IX_StokEntiti_StokLokasiId",
                schema: "Stok",
                table: "StokEntiti",
                column: "StokLokasiId");

            migrationBuilder.CreateIndex(
                name: "IX_StokEntiti_StorEntitiId",
                schema: "Stok",
                table: "StokEntiti",
                column: "StorEntitiId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiBarisId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiBarisId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiPetakId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiPetakId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiRakId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiRakId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiSeksyenId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiSeksyenId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiStorEntitiId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiStorEntitiId");

            migrationBuilder.CreateIndex(
                name: "IX_StokLokasi_LokasiTingkatId",
                schema: "Stok",
                table: "StokLokasi",
                column: "LokasiTingkatId");

            migrationBuilder.CreateIndex(
                name: "IX_StorEntiti_KategoriStorId",
                schema: "Stor",
                table: "StorEntiti",
                column: "KategoriStorId");

            migrationBuilder.CreateIndex(
                name: "IX_TerimaanStok_JenisTerimaanId",
                schema: "Stok",
                table: "TerimaanStok",
                column: "JenisTerimaanId");

            migrationBuilder.CreateIndex(
                name: "IX_TerimaanStokDetail_StokEntitiId",
                schema: "Stok",
                table: "TerimaanStokDetail",
                column: "StokEntitiId");

            migrationBuilder.CreateIndex(
                name: "IX_TerimaanStokDetail_TerimaanStokId",
                schema: "Stok",
                table: "TerimaanStokDetail",
                column: "TerimaanStokId");

            migrationBuilder.CreateIndex(
                name: "UX_UnitUkuran_Kod",
                schema: "Definisi",
                table: "UnitUkuran",
                column: "Kod",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovalLogs");

            migrationBuilder.DropTable(
                name: "JenisPeruntukan",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "KeluaranStokDetail",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "KlasifikasiJawatan",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "TerimaanStokDetail",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "UnitUkuran",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "KeluaranStok",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "StokEntiti",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "TerimaanStok",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "StatusStok",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "StokLokasi",
                schema: "Stok");

            migrationBuilder.DropTable(
                name: "Stok",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "JenisTerimaan",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "LokasiBaris",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "LokasiPetak",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "LokasiRak",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "LokasiSeksyen",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "LokasiTingkat",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "StorEntiti",
                schema: "Stor");

            migrationBuilder.DropTable(
                name: "KategoriStok",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "KategoriStor",
                schema: "Definisi");

            migrationBuilder.DropTable(
                name: "KlasifikasiStok",
                schema: "Definisi");
        }
    }
}
