using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS_API_Example.Features.definisi_klasifikasi_jawatan
{
    public static class UpdateKlasifikasiJawatan
    {
        public record Command(int Id, string Kod, string Klasifikasi, int? jenisKelulusan, string? komen) : IRequest<Response?>;
        public record Response(int Id, string Kod, string Klasifikasi);
        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                //var entity = await context.KlasifikasiJawatan.FindAsync(request.Id);
                //if (entity == null)
                //{
                //    return null; // or throw an exception
                //}
                ////entity.Kod = request.Kod;
                //entity.Klasifikasi = request.Klasifikasi;

                //await context.SaveChangesAsync(cancellationToken);
                //return new Response(entity.KlasifikasiJawatanId, entity.Kod, entity.Klasifikasi);
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var entity = await context.KlasifikasiJawatan.FindAsync(request.Id);
                    if (entity == null)
                    {
                        return null; // or throw an exception
                    }

                    entity.Klasifikasi = request.Klasifikasi;

                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.jenisKelulusan);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Definisi_KlasifikasiJawatan,
                        EntityId = entity.Id,
                        ActionType = actionType,
                        Comments = request.komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return new Response(entity.Id, entity.Kod, entity.Klasifikasi);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
        }
    }
}
