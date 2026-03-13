using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stor.stor_entiti
{
    public static class UpdateStorEntiti
    {
        public record Command(
            int Id,
            int KategoriStorId,
            string Kod,
            string Nama,
            string? Lokasi,
            string? Address1,
            string? Address2,
            string? Address3,
            string? Bandar,
            string? Poskod,
            string? Negeri,
            int? jenisKelulusan,
            string? komen) : IRequest<Response?>;

        public record Response(int Id, int KategoriStorId, string KategoriStorKod, string Kod, string Nama);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var entity = await context.StorEntiti
                        .Include(x => x.KategoriStor)
                        .FirstOrDefaultAsync(x => x.StorEntitiId == request.Id, cancellationToken);

                    if (entity == null)
                    {
                        return null; // or throw an exception
                    }

                    // Validate KategoriStor exists
                    var kategoriStorExists = await context.KategoriStor
                        .AnyAsync(x => x.Id == request.KategoriStorId && x.ISDELETED == false, cancellationToken);

                    if (!kategoriStorExists)
                    {
                        return null; // or throw an exception
                    }

                    entity.KategoriStorId = request.KategoriStorId;
                    entity.Kod = request.Kod;
                    entity.Nama = request.Nama;
                    entity.Lokasi = request.Lokasi;
                    entity.Address1 = request.Address1;
                    entity.Address2 = request.Address2;
                    entity.Address3 = request.Address3;
                    entity.Bandar = request.Bandar;
                    entity.Poskod = request.Poskod;
                    entity.Negeri = request.Negeri;

                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.jenisKelulusan);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Stor_StorEntiti,
                        EntityId = entity.StorEntitiId,
                        ActionType = actionType,
                        Comments = request.komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return new Response(
                        entity.StorEntitiId,
                        entity.KategoriStorId,
                        entity.KategoriStor?.Kod ?? string.Empty,
                        entity.Kod,
                        entity.Nama);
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