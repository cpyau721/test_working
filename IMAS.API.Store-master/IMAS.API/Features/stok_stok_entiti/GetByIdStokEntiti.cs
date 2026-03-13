using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stok.stok_entiti
{
    public static class GetByIdStokEntiti
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            string Keterangan,
            int? StokId,
            string? StokNama,
            int? KategoriStokId,
            int? StorEntitiId,
            string? StorEntitiNama,
            // Location details from StokLokasi
            int StokLokasiId,
            int? LokasiStorEntitiId,
            string? LokasiStorEntitiNama,
            int? LokasiSeksyenId,
            string? SeksyenKod,
            string? SeksyenKeterangan,
            int? LokasiBarisId,
            string? BarisKod,
            string? BarisKeterangan,
            int? LokasiRakId,
            string? RakKod,
            string? RakKeterangan,
            int? LokasiTingkatId,
            string? TingkatKod,
            string? TingkatKeterangan,
            int? LokasiPetakId,
            string? PetakKod,
            string? PetakKeterangan,
            string LokasiPenuh,
            string KeteranganLokasiPenuh,
            // New properties
            decimal? ParasMinima,
            decimal? ParasMaximum,
            decimal? ParasMohon,
            decimal JumlahTerimaan,
            decimal JumlahKeluaran,
            decimal BakiSemasa,
            decimal? HargaUnitAsal,
            decimal? HargaUnitTerkini,
            bool IsActive,
            int? JenisKelulusan,
            int? StatusStokId,
            string? StatusStokKod,
            string? StatusStokKeterangan,
            DateTime? TarikhDaftar,
            DateTime? TarikhProduksi,
            DateTime? TarikhLuput,
            List<LogResponse> SejarahCatatan);

        public record LogResponse(DateTime? tarikh, string? ubahOleh, StatusTypeEnum jenisKelulusan, string? ulasan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entity = await context.StokEntiti
                    .Include(x => x.Stok)
                    .Include(x => x.StorEntiti)
                    .Include(x => x.StatusStok)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Seksyen)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Baris)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Rak)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Tingkat)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Petak)
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity == null)
                {
                    return null;
                }

                // Get KategoriStok description
             //   var kategoriStokDesc = GetKategoriStokDescription(entity.KategoriStok);

                // Get approval logs
                var logs = await context.ApprovalLogs
                    .Where(log => log.EntityId == entity.Id &&
                                  log.EntityTypeId == (int)EntityTypeEnum.Stok_StokEntiti)
                    .OrderByDescending(log => log.SYSDATECREATED)
                    .Select(log => new LogResponse(
                        log.SYSDATECREATED,
                        log.SYSUSERCREATED,
                        log.ActionType,
                        log.Comments
                    ))
                    .ToListAsync(cancellationToken);

                var response = new Response(
                    entity.Id,
                    entity.Keterangan,
                    entity.StokId,
                    entity.Stok?.Nama,
                    entity.Stok?.KategoriStokId,
                    entity.StorEntitiId,
                    entity.StorEntiti?.Nama,
                    //entity.StokLokasiId,
                    entity.StokLokasi?.Id ?? 0,
                    entity.StokLokasi?.LokasiStorEntitiId ?? 0,
                    entity.StokLokasi?.StorEntiti?.Nama,
                    entity.StokLokasi?.LokasiSeksyenId ?? 0,
                    entity.StokLokasi?.Seksyen?.Kod ?? string.Empty,
                    entity.StokLokasi?.Seksyen?.Keterangan ?? string.Empty,
                    entity.StokLokasi?.LokasiBarisId,
                    entity.StokLokasi?.Baris?.Kod,
                    entity.StokLokasi?.Baris?.Keterangan,
                    entity.StokLokasi?.LokasiRakId,
                    entity.StokLokasi?.Rak?.Kod,
                    entity.StokLokasi?.Rak?.Keterangan,
                    entity.StokLokasi?.LokasiTingkatId,
                    entity.StokLokasi?.Tingkat?.Kod,
                    entity.StokLokasi?.Tingkat?.Keterangan,
                    entity.StokLokasi?.LokasiPetakId,
                    entity.StokLokasi?.Petak?.Kod,
                    entity.StokLokasi?.Petak?.Keterangan,
                    entity.StokLokasi?.KodLokasiPenuh ?? string.Empty,
                    entity.StokLokasi?.KeteranganLokasiPenuh ?? string.Empty,
                    // New properties
                    entity.ParasMinima,
                    entity.ParasMaximum,
                    entity.ParasMohon,
                    entity.JumlahTerimaan,
                    entity.JumlahKeluaran,
                    entity.BakiSemasa,
                    entity.HargaUnitAsal,
                    entity.HargaUnitTerkini,
                    entity.IsActive,
                    entity.StatusId,
                    entity.StatusStokId,
                    entity.StatusStok?.Kod,
                    entity.StatusStok?.Keterangan,
                    entity.SYSDATECREATED,
                    entity.TarikhProduksi,
                    entity.TarikhLuput,
                    logs);

                return response;
            }

        }
    }
}