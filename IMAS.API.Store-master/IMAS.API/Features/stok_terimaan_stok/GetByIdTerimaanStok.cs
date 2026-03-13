using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_terimaan_stok
{
    public class GetByIdTerimaanStok
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            Guid TerimaanStokGuid,
            string NoRujukan,
            string NamaKakitangan,
            int JenisTerimaanId,
            string? JenisTerimaanKeterangan,
            string NamaPembekal,
            DateTime? TarikhLO,
            string NoLO,
            DateTime? TarikhDO,
            string NoDO,
            DateTime TarikhTerima,
            string? MaklumatPengangkutan,
            string? Catatan,
            int StatusId,
            List<DetailResponse> Details,
            List<LogResponse> SejarahCatatan);

        public record DetailResponse(
            int Id,
            Guid DetailGuid,
            int StokEntitiId,
            string StokNama,
            decimal Kuantiti,
            decimal HargaPerUnit,
            decimal JumlahHarga);

        public record LogResponse(
            DateTime? tarikh,
            string ubahOleh,
            StatusTypeEnum jenisKelulusan,
            string? ulasan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                return await context.TerimaanStok
                    .Where(x => x.Id == request.Id)
                    .Select(x => new Response(
                        x.Id,
                        x.TerimaanStokGuid,
                        x.NoRujukan,
                        x.NamaKakitangan,
                        x.JenisTerimaanId,
                        x.JenisTerimaan != null ? x.JenisTerimaan.Keterangan : null,
                        x.NamaPembekal,
                        x.TarikhLO,
                        x.NoLO,
                        x.TarikhDO,
                        x.NoDO,
                        x.TarikhTerima,
                        x.MaklumatPengangkutan,
                        x.Catatan,
                        x.StatusId,
                        // Mapping the details list
                        x.TerimaanStokDetails.Select(d => new DetailResponse(
                            d.Id,
                            d.TerimaanStokDetailGuid,
                            d.StokEntitiId,
                            d.StokEntiti.Stok.Nama,
                            d.Kuantiti,
                            d.HargaPerUnit,
                            d.JumlahHarga
                        )).ToList(),
                        context.ApprovalLogs
                            .Where(log => log.EntityId == x.Id && log.EntityTypeId == (int)EntityTypeEnum.Stok_TerimaanStok)
                            .OrderByDescending(log => log.SYSDATECREATED)
                            .Select(log => new LogResponse(log.SYSDATECREATED, log.SYSUSERCREATED, log.ActionType, log.Comments))
                            .ToList()
                    )).FirstOrDefaultAsync(cancellationToken);
            }
        }
    }
}
