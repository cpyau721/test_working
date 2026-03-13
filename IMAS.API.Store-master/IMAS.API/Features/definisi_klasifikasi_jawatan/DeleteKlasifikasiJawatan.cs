using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS_API_Example.Features.definisi_klasifikasi_jawatan
{
    public static class DeleteKlasifikasiJawatan
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var entity = await context.KlasifikasiJawatan.FindAsync(request.Id);
                if (entity == null)
                {
                    return false; // or throw an exception
                }
                // Set the entity as deleted
                entity.SetModified("StoreUser");
                var (statusId, actionType, isActive) = ApprovalUpdateMapper.DeleteStatus(request.jenisKelulusan);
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
                return true;
            }
        }
    }
}
