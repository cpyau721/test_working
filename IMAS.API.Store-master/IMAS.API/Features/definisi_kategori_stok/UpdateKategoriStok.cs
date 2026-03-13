using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS_API_Example.Features.definisi_kategori_stok
{
    public static class UpdateKategoriStok
    {
        public record Command(int Id,int klasifikasiStokId, string kodSub, string keterangan, int? jenisKelulusan, string? komen) : IRequest<Response?>;
        public record Response(int Id, int klasifikasiStokId, string kodSub, string keterangan);
        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                //var entity = await context.KategoriStok.FindAsync(request.Id);
                //if (entity == null)
                //{
                //    return null; // or throw an exception
                //}
                //entity.Keterangan = request.keterangan;

                //await context.SaveChangesAsync(cancellationToken);
                //return new Response(entity.KategoriStokId, entity.KlasifikasiStokId, entity.KodSub, entity.Keterangan);
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var entity = await context.KategoriStok.FindAsync(request.Id);
                    if (entity == null)
                    {
                        return null; // or throw an exception
                    }

                    entity.Keterangan = request.keterangan;

                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.jenisKelulusan);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Definisi_KategoriStok,
                        EntityId = entity.Id,
                        ActionType = actionType,
                        Comments = request.komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return new Response(entity.Id, entity.KlasifikasiStokId, entity.KodSub, entity.Keterangan);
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
