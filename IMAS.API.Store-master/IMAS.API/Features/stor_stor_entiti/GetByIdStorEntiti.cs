using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stor.stor_entiti
{
    public static class GetByIdStorEntiti
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            int KategoriStorId,
            string KategoriStorKod,
            string KategoriStorKeterangan,
            string Kod,
            string Nama,
            string? Lokasi,
            string? Address1,
            string? Address2,
            string? Address3,
            string? Bandar,
            string? Poskod,
            string? Negeri,
            bool IsActive,
            int? JenisKelulusan,
            List<LogResponse> SejarahCatatan);

        public record LogResponse(DateTime? tarikh, string? ubahOleh, StatusTypeEnum jenisKelulusan, string? ulasan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entity = await context.StorEntiti
                    .Include(x => x.KategoriStor)
                    .Where(x => x.StorEntitiId == request.Id)
                    .Select(x => new Response(
                            x.StorEntitiId,
                            x.KategoriStorId,
                            x.KategoriStor.Kod,
                            x.KategoriStor.Keterangan,
                            x.Kod,
                            x.Nama,
                            x.Lokasi,
                            x.Address1,
                            x.Address2,
                            x.Address3,
                            x.Bandar,
                            x.Poskod,
                            x.Negeri,
                            x.IsActive,
                            x.StatusId,
                            context.ApprovalLogs
                                .Where(log => log.EntityId == x.StorEntitiId &&
                                            log.EntityTypeId == (int)EntityTypeEnum.Stor_StorEntiti)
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

                if (entity == null)
                {
                    return null; // or throw an exception
                }
                return entity;
            }
        }
    }
}