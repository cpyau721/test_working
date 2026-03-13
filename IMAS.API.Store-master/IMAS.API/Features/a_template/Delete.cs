using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS.API.Features.a_template
{
    public class Delete
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                //change the entity. Make sure the entity is registered in context first
                var entity = await context.JenisPeruntukan.FindAsync(request.Id);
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
                    EntityTypeId = (int)EntityTypeEnum.Definisi_JenisPeruntukan,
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
