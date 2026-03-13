using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace IMAS_API_Example.Features.definisi_lokasi_seksyen
{
    public static class GetByIdLokasiSeksyen
    {
        public record Query(int Id) : IRequest<Response?>;

        public record Response(int Id, string Kod, string Keterangan, bool IsActive, int? jenisKelulusan, List<LogResponse> SejarahCatatan);
        public record LogResponse(DateTime? tarikh, string? ubahOleh, StatusTypeEnum jenisKelulusan, string? ulasan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {
            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {
                var entity = await context.LokasiSeksyen
                    .Where(x => x.Id == request.Id)
                    .Select(x => new Response(
                            x.Id,
                            x.Kod,
                            x.Keterangan,
                            x.IsActive,
                            x.StatusId,
                            context.ApprovalLogs
                                .Where(log => log.EntityId == x.Id &&
                                            log.EntityTypeId == (int)EntityTypeEnum.Definisi_LokasiSeksyen)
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