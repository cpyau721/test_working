using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    public static class DeleteKeluaranStok
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var entity = await context.KeluaranStok
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                if (entity == null)
                {
                    return false;
                }

                // Cannot delete if already approved/processed
                if (entity.StatusId == 5 && entity.IsActive)
                {
                    return false;
                }

                // Soft delete header and all details
                entity.SetModified("System");
                switch (request.jenisKelulusan)
                {
                    case 8:
                        entity.StatusId = (int)StatusTypeEnum.PendingDelete;
                        break;
                    case 9:
                        entity.StatusId = (int)StatusTypeEnum.Deleted;
                        entity.SetDeleted();
                        break;
                }

                foreach (var detail in entity.Details)
                {
                    detail.SetModified("System");
                    detail.SetDeleted();
                }

                await context.SaveChangesAsync(cancellationToken);
                return true;
            }
        }
    }
}
