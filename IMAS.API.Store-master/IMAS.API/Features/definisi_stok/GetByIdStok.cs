using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static IMAS_API_Example.Features.definisi_kategori_stor.GetByIdKategoriStor;

namespace IMAS.API.Features.definisi_stok
{
    public class GetByIdStok
    {
        public record Query(int Id) : IRequest<Response?>; 

        //public record Response(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string Jenama, string Model, string Status, bool IsActive, int? JenisKelulusan, List<LogResponse> SejarahCatatan);
        public record Response(int Id, int KategoriStokId, string KategoriStokKodSub, string KodStok, string Nama, string Keterangan, string? ImageUrl, bool IsActive, int? JenisKelulusan, List<LogResponse> SejarahCatatan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entity = await context.Stok
                    .Where(x => x.Id == request.Id)
                    .Select(x => new Response(
                        x.Id,
                        x.KategoriStokId,
                        x.KategoriStok.KodSub,
                        x.KodStok,
                        x.Nama,
                        x.Keterangan,
                        x.ImageUrl,
                        x.IsActive,
                        x.StatusId,
                        context.ApprovalLogs
                            .Where(log => log.EntityId == x.Id &&
                                          log.EntityTypeId == (int)EntityTypeEnum.Definisi_Stok)
                            .OrderByDescending(log => log.SYSDATECREATED)
                            .Select(log => new LogResponse(
                                log.SYSDATECREATED,
                                log.SYSUSERCREATED,
                                log.ActionType,
                                log.Comments
                            ))
                            .ToList()
                    ))
                    .FirstOrDefaultAsync(cancellationToken);

                return entity;
            }
        }
    }
}
