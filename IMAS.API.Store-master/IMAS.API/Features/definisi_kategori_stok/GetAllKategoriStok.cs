using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;

namespace IMAS_API_Example.Features.definisi_kategori_stok
{
    public static class GetAllKategoriStok
    {
        public class Query : IRequest<DataGridResponse<Response>>
        {
            public DataGridRequest Request { get; set; } = new();
            public string? ViewType { get; set; }
            public int? CurrentUserId { get; set; }
        }

        public class Response
        {
            public int Id { get; set; }
            public int KlasifikasiStokId { get; set; }
            public string KlasifikasiStokKod { get; set; } = string.Empty;
            public string KodSub { get; set; } = string.Empty;
            public string Keterangan { get; set; } = string.Empty;
            public bool? IsActive { get; set; }
            public int? JenisKelulusan { get; set; }
        }

        public class Handler : IRequestHandler<Query, DataGridResponse<Response>>
        {
            private readonly MyStoreDbContext _context;

            public Handler(MyStoreDbContext context)
            {
                _context = context;
            }

            public async Task<DataGridResponse<Response>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = _context.KategoriStok.AsQueryable();

                // Apply additional filters based on ViewType
                switch (request.ViewType?.ToLower())
                {
                    case "review":
                        query = query.Where(x => x.IsActive == false && (x.StatusId == 2 || x.StatusId == 3));
                        break;

                    case "approve":
                        query = query.Where(x => (x.IsActive == false || x.IsActive == true) && (x.StatusId == 4 || x.StatusId == 5));
                        break;

                    default:
                        // No additional filtering
                        break;
                }
                query = query.Where(x => x.ISDELETED == false);

                query = query
                    .ApplySearch(request.Request.SearchTerm, "KodSub", "Keterangan")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                var mappedQuery = query.Select(x => new Response
                {
                    Id = x.Id,
                    KlasifikasiStokId = x.KlasifikasiStokId,
                    KlasifikasiStokKod = x.KlasifikasiStok.Kod,
                    KodSub = x.KodSub,
                    Keterangan = x.Keterangan,
                    IsActive = x.IsActive,
                    JenisKelulusan = x.StatusId
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}