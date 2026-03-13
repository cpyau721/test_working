using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_stok
{
    public static class GetByIdPindahanStok
    {

        public record Query(int Id) : IRequest<Response?>;

        public record Response(
            int Id,
            string Refno,
            DateTime TarikhMohon,
            int? PegMohonId,
            DateTime? TarikhSah,
            DateTime? TarikhLulus,
            int? StoreIdPemohon,
            int? StoreIdPengeluar,
            int? PegSahId,
            int? PegTerimaId,
            int? PeglulusId,
            DateTime? TarikhTerima,
            string? Catatan,
            string? CatatanPengeluar,
            int StatusId,
            int? StatusBungkus,
            List<DetailResponse> Details,
            List<BungkusanResponse> Bungkusan
        );

        public record DetailResponse(
            int Id,
            string? Refno,
            int PindahanStokId,
            int StokEntitiId,
            int? StoreId,
            decimal? KuantitiMohon,
            decimal? KuantitiTerima,
            decimal? KuantitiLulus,
            string? MeasurementCode,
            int Status,
            decimal UnitPrice,
            decimal TotalPrice,
            decimal? BakiSemasa,
            string? Catatan
        );


        public record BungkusanResponse(
            int Id,
            int? RefNoStor,
            DateTime TarikhMohon,
            int? PegMohonId,
            string StorMohon,
            string StorPengeluar,
            int? PegPeriksaId,
            DateTime? TarikhPeriksa,
            int? PegBungkusId,
            DateTime? TarikhBungkus,
            int? PegTerimaId,
            DateTime? TarikhTerima,
            string? Catatan,
            int StatusId,
            bool IsActive,
            List<BungkusanDetailResponse> Details
        );


        public record BungkusanDetailResponse(
            int Id,
            string? Refno,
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

                return await context.PindahanStok
                    .Where(x => x.Id == request.Id && x.ISDELETED == false)
                    .Select(x => new Response(
                        x.Id,
                        x.Refno,
                        x.TarikhMohon,
                        x.PegMohonId,
                        x.TarikhSah,
                        x.TarikhLulus,
                        x.StoreIdPemohon,
                        x.StoreIdPengeluar,
                        x.PegSahId,
                        x.PegTerimaId,
                        x.PeglulusId,
                        x.TarikhTerima,
                        x.Catatan,
                        x.CatatanPengeluar,
                        x.StatusId,
                        x.StatusBungkus,

                        // PindahanStokDetail
                        x.Details.Select(d => new DetailResponse(
                            d.Id,
                            d.Refno,
                            d.PindahanStokId,
                            d.StokEntitiId,
                            d.StoreId,
                            d.KuantitiMohon,
                            d.KuantitiTerima,
                            d.KuantitiLulus,
                            d.MeasurementCode,
                            d.Status,
                            d.UnitPrice,
                            d.TotalPrice,
                            d.BakiSemasa,
                            d.Catatan
                        )).ToList(),

                        // PindahanBungkusan
                        x.Bungkusan.Select(b => new BungkusanResponse(
                            b.Id,
                            b.RefNoStor,
                            b.TarikhMohon,
                            b.PegMohonId,
                            b.StorMohon,
                            b.StorPengeluar,
                            b.PegPeriksaId,
                            b.TarikhPeriksa,
                            b.PegBungkusId,
                            b.TarikhBungkus,
                            b.PegTerimaId,
                            b.TarikhTerima,
                            b.Catatan,
                            b.StatusId,
                            b.IsActive,

                            b.Details.Select(bd => new BungkusanDetailResponse(
                                bd.Id,
                                bd.Refno,
                                bd.StoreId,
                                bd.KuantitiDiBungkus,
                                bd.MaklumatPembungkusan,
                                bd.MaklumatPenghantaran,
                                bd.Catatan,
                                bd.Status
                            )).ToList()

                        )).ToList()

                    ))
                    .FirstOrDefaultAsync(cancellationToken);

            }

        }

    }
}