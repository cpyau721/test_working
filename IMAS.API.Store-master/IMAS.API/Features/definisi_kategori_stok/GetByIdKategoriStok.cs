using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static IMAS_API_Example.Features.definisi_kategori_stor.GetByIdKategoriStor;

namespace IMAS_API_Example.Features.definisi_kategori_stok
{
    public static class GetByIdKategoriStok
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(int Id, int KlasifikasiStokId, string? KlasifikasiStokKod, string KodSub, string Keterangan, bool IsActive, int? jenisKelulusan, List<LogResponse> SejarahCatatan);
        public record LogResponse(
            DateTime? Tarikh,
            string? UbahOleh,
            StatusTypeEnum JenisKelulusan,
            string? Ulasan);
        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entities = await context.KategoriStok
                        .Where(x => x.Id == request.Id)
                        .Select(x => new Response( // Main Response Record
                            x.Id,
                            x.KlasifikasiStokId,
                            x.KlasifikasiStok.Kod,
                            x.KodSub,
                            x.Keterangan,
                            
                            x.IsActive,
                            x.StatusId,
                            context.ApprovalLogs
                                .Where(log => log.EntityId == x.Id &&
                                              log.EntityTypeId == (int)EntityTypeEnum.Definisi_KategoriStor)
                                .OrderByDescending(log => log.SYSDATECREATED)
                                .Select(log => new LogResponse( // LogResponse record 
                                    log.SYSDATECREATED,
                                    log.SYSUSERCREATED,
                                    log.ActionType,
                                    log.Comments
                                ))
                                .ToList()
                        ))
                        .FirstOrDefaultAsync(cancellationToken);

                if (entities == null)
                {
                    return null; // or throw an exception
                }
                return entities;
            }
        }
    }
}
