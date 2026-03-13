using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS_API_Example.Features.definisi_unit_ukuran
{
    public static class DeleteUnitUkuran
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var entity = await context.UnitUkuran.FindAsync(request.Id);
                if (entity == null)
                {
                    return false; // or throw an exception
                }
                // Set the entity as deleted
                entity.SetModified("StoreUser");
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
                await context.SaveChangesAsync(cancellationToken);
                return true;
            }
        }
    }
}
