using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_bungkusan
{
    public static class GetByIdPindahanBungkusan
    {

        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            string Refno,
            DateTime TarikhMohon,
            List<DetailResponse> Details
        );

        public record DetailResponse(
            int Id,
            string? Refno,
            int PindahanBungkusanId,
            int StoreId,
            decimal? KuantitiDiBungkus,
            string? MaklumatPembungkusan,
            string? MaklumatPenghantaran,
            string? Catatan,
            int Status
        );

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, Response?>
        {

            public async Task<Response?> Handle(Query request, CancellationToken cancellationToken)
            {

                return await context.PindahanBungkusan
                    .Include(x => x.Details)
                    .Where(x => x.Id == request.Id && x.ISDELETED == false)
                    .Select(x => new Response(
                        x.Id,
                        x.Refno,
                        x.TarikhMohon,
                        x.Details.Select(d => new DetailResponse(
                            d.Id,
                            d.Refno,
                            d.PindahanBungkusanId,
                            d.StoreId,
                            d.KuantitiDiBungkus,
                            d.MaklumatPembungkusan,
                            d.MaklumatPenghantaran,
                            d.Catatan,
                            d.Status
                        )).ToList()
                    ))
                    .FirstOrDefaultAsync(cancellationToken);

            }

        }

    }
}