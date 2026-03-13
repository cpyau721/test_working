using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_stok
{
    public static class GetAllPindahanStok
    {

        public class Query : IRequest<DataGridResponse<Response>>
        {
            public DataGridRequest Request { get; set; } = new();
            public string? ViewType { get; set; }
        }

        public class Response
        {
            public int Id { get; set; }
            public string? Refno { get; set; }
            public DateTime TarikhMohon { get; set; }
            public int? PegMohonId { get; set; }
            public DateTime? TarikhSah { get; set; }
            public DateTime? TarikhLulus { get; set; }
            public int? StoreIdPemohon { get; set; }
            public int? StoreIdPengeluar { get; set; }
            public int? PegSahId { get; set; }
            public int? PegTerimaId { get; set; }
            public int? PeglulusId { get; set; }
            public DateTime? TarikhTerima { get; set; }
            public string? Catatan { get; set; }
            public string? CatatanPengeluar { get; set; }
            public int StatusId { get; set; }
            public int? StatusBungkus { get; set; }
        }

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, DataGridResponse<Response>>
        {

            public async Task<DataGridResponse<Response>> Handle(Query request, CancellationToken cancellationToken)
            {

                var query = context.PindahanStok.AsQueryable();

                /**/
                // Apply view filters
                switch (request.ViewType?.ToLower())
                {
                    case "permohonan baru":
                    case "new":
                        query = query.Where(x => x.StatusId == 1); // Draf
                        break;

                    case "review":
                        query = query.Where(x => x.IsActive == false && (x.StatusId == 2 || x.StatusId == 3));
                        break;

                    case "approve":
                        query = query.Where(x => (x.IsActive == false || x.IsActive == true) && (x.StatusId == 4 || x.StatusId == 5));
                        break;

                    case "rejected":
                        query = query.Where(x => x.StatusId == 6);
                        break;

                    case "completed":
                        query = query.Where(x => x.StatusId == 5 && x.IsActive == true);
                        break;

                    default:
                        break;
                }

                query = query.Where(x => x.ISDELETED == false);

                query = query
                    .ApplySearch(request.Request.SearchTerm, "Refno")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                if (string.IsNullOrEmpty(request.Request.SortBy))
                {
                    query = query.OrderByDescending(x => x.TarikhMohon);
                }

                var mapped = query.Select(x => new Response
                {
                    Id = x.Id,
                    Refno = x.Refno,
                    TarikhMohon = x.TarikhMohon,
                    PegMohonId = x.PegMohonId,
                    TarikhSah = x.TarikhSah,
                    TarikhLulus = x.TarikhLulus  ,
                    StoreIdPemohon = x.StoreIdPemohon,
                    StoreIdPengeluar = x.StoreIdPengeluar,
                    PegSahId = x.PegSahId,
                    PegTerimaId = x.PegTerimaId,
                    PeglulusId = x.PeglulusId,
                    TarikhTerima = x.TarikhTerima,
                    Catatan = x.Catatan,
                    CatatanPengeluar = x.CatatanPengeluar,
                    StatusId = x.StatusId,
                    StatusBungkus = x.StatusBungkus
                });

                return await mapped.ToDataGridResponseAsync(request.Request);

            }

        }

    }
}