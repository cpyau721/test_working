using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS.API.Shared.Services;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS.API.Features.definisi_stok
{
    public class DeleteStok
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;
         
        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

                var entity = await context.Stok.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
                if (entity == null)
                {
                    return false;
                }

                entity.SetModified("StoreUser");
                var (statusId, actionType, isActive) = ApprovalUpdateMapper.DeleteStatus(request.jenisKelulusan);
                entity.StatusId = statusId;
                entity.IsActive = isActive;

                var log = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Definisi_StatusStok,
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