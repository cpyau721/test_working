using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_bungkusan
{
    public static class DeletePindahanBungkusan
    {

        public record Command(int Id) : IRequest<bool>;

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, bool>
        {

            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {

                var entity = await context.PindahanBungkusan
                            .Include(x => x.Details)
                            .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                if (entity == null)
                {
                    return false;
                }


                // Soft delete header and all details
                entity.SetModified("System");
                entity.SetDeleted();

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