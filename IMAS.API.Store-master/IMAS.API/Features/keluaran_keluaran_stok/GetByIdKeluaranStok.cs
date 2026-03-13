using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    public static class GetByIdKeluaranStok
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            string NoRujukan,
            DateTime TarikhMohon,
            DateTime? TarikhAmbil,
            // Applicant
            int? PemohonId,
            string NamaPemohon,
            string? Jabatan,
            string? Jawatan,
            int? StorEntitiPemohonId,
            string? StorEntitiPemohonNama,
            // Issuing store
            int StorEntitiId,
            string StorEntitiKod,
            string StorEntitiNama,
            // Verify / Approve
            string? VerifyBy,
            DateTime? VerifyDate,
            DateTime? ApproveDate,
            // Recipient
            int? PenerimaId,
            string? NamaPenerima,
            DateTime? TarikhTerima,
            // Notes
            string? TujuanCatatan,
            string? CatatanPengeluar,
            // Flags
            bool? StatusBungkus,
            bool IsActive,
            int StatusId,
            // Collections
            List<DetailResponse> Details,
            List<LogResponse> SejarahCatatan);

        public record DetailResponse(
            int Id,
            int StokEntitiId,
            string? KodStok,
            string? NamaStok,
            int? StoreId,
            string? StoreNama,
            decimal KuantitiMinta,
            decimal? KuantitiLulus,
            decimal? KuantitiTerima,
            decimal BakiSemasa,
            decimal? UnitPrice,
            decimal? TotalPrice,
            string? MeasurementCode,
            string? Catatan,
            string? CatatanPengeluar,
            int? Status,
            string? ImejStok);

        public record LogResponse(
            DateTime? Tarikh,
            string? UbahOleh,
            StatusTypeEnum JenisKelulusan,
            string? Ulasan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entity = await context.KeluaranStok
                    .Include(x => x.StorEntiti)
                    .Include(x => x.StorEntitiPemohon)
                    //.Include(x => x.StatusId)
                    .Include(x => x.Details.Where(d => d.ISDELETED == false))
                        .ThenInclude(d => d.StokEntiti)
                            .ThenInclude(s => s!.Stok)
                    .Include(x => x.Details.Where(d => d.ISDELETED == false))
                        .ThenInclude(d => d.Store)
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                if (entity == null)
                {
                    return null;
                }

                // Get approval logs
                var logs = await context.ApprovalLogs
                    .Where(log => log.EntityId == entity.Id &&
                                  log.EntityTypeId == (int)EntityTypeEnum.Keluaran_KeluaranStok)
                    .OrderByDescending(log => log.SYSDATECREATED)
                    .Select(log => new LogResponse(
                        log.SYSDATECREATED,
                        log.SYSUSERCREATED,
                        log.ActionType,
                        log.Comments))
                    .ToListAsync(cancellationToken);

                // Map details
                var detailResponses = entity.Details.Select(d => new DetailResponse(
                    d.Id,
                    d.StokEntitiId,
                    d.StokEntiti?.Stok?.Nama?.Substring(0, Math.Min(d.StokEntiti.Stok.Nama?.Length ?? 0, 20)),
                    d.StokEntiti?.Stok?.Nama,
                    d.StoreId,
                    d.Store?.Nama,
                    d.KuantitiMinta,
                    d.KuantitiLulus,
                    d.KuantitiTerima,
                    d.BakiSemasa ?? d.StokEntiti?.BakiSemasa ?? 0,
                    d.UnitPrice,
                    d.TotalPrice,
                    d.MeasurementCode,
                    d.Catatan,
                    d.CatatanPengeluar,
                    d.Status,
                    null // ImejStok - placeholder for future implementation
                )).ToList();

                return new Response(
                    entity.Id,
                    entity.NoRujukan,
                    entity.TarikhMohon,
                    entity.TarikhAmbil,
                    entity.PemohonId,
                    entity.NamaPemohon,
                    entity.Jabatan,
                    entity.Jawatan,
                    entity.StorEntitiPemohonId,
                    entity.StorEntitiPemohon?.Nama,
                    entity.StorEntitiId,
                    entity.StorEntiti?.Kod ?? string.Empty,
                    entity.StorEntiti?.Nama ?? string.Empty,
                    entity.VerifyBy,
                    entity.VerifyDate,
                    entity.ApproveDate,
                    entity.PenerimaId,
                    entity.NamaPenerima,
                    entity.TarikhTerima,
                    entity.TujuanCatatan,
                    entity.CatatanPengeluar,
                    entity.StatusBungkus,
                    entity.IsActive,
                    entity.StatusId,
                    detailResponses,
                    logs);
            }
        }
    }
}