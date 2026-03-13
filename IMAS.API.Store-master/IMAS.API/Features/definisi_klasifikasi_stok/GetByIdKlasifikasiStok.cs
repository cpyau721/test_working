using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static IMAS_API_Example.Features.definisi_kategori_stor.GetByIdKategoriStor;

namespace IMAS_API_Example.Features.definisi_klasifikasi_stok
{
    public static class GetByIdKlasifikasiStok
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(int Id, string Kod, string Klasifikasi, bool IsActive, int? jenisKelulusan, List<LogResponse> SejarahCatatan);
        public record LogResponse(DateTime? tarikh, string? ubahOleh, StatusTypeEnum jenisKelulusan, string? ulasan);
        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entities = await context.KlasifikasiStok
                        .Where(x => x.Id == request.Id)
                        .Select(x => new Response( // Main Response Record
                            x.Id,
                            x.Kod,
                            x.Klasifikasi,
                            
                            x.IsActive,
                            x.StatusId,
                            context.ApprovalLogs
                                .Where(log => log.EntityId == x.Id &&
                                              log.EntityTypeId == (int)EntityTypeEnum.Definisi_KlasifikasiStok)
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
