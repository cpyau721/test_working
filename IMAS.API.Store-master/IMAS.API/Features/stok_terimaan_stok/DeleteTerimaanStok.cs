using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_terimaan_stok
{
    public class DeleteTerimaanStok
    {
        public record Command(int Id, int? jenisKelulusan, string? komen) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var entity = await context.TerimaanStok.FindAsync(request.Id);

                if (entity == null)
                {
                    return false;
                }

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