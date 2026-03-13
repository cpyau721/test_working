using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;

namespace IMAS.API.Features.definisi_stok
{
    public class GetAllStok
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
            public int KategoriStokId { get; set; }
            public string KategoriStokKodSub { get; set; }
            public string KodStok { get; set; } = string.Empty;
            public string Nama { get; set; } = string.Empty;
            public string Keterangan { get; set; } = string.Empty;
            public string? ImageUrl { get; set; }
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
                var query = _context.Stok.AsQueryable();

                switch (request.ViewType?.ToLower())
                {
                    case "review":
                        query = query.Where(x => x.IsActive == false && (x.StatusId == 2 || x.StatusId == 3));
                        break;

                    case "approve":
                        query = query.Where(x => (x.IsActive == false || x.IsActive == true) && (x.StatusId == 4 || x.StatusId == 5));
                        break;

                    default:
                        break;
                }

                query = query.Where(x => x.ISDELETED == false);

                query = query
                    .ApplySearch(request.Request.SearchTerm, "KodStok", "Nama", "Jenama", "Model")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                var mappedQuery = query.Select(x => new Response
                {
                    Id = x.Id,
                    KategoriStokId = x.KategoriStokId,
                    KategoriStokKodSub = x.KategoriStok!.KodSub,
                    KodStok = x.KodStok,
                    Nama = x.Nama,
                    Keterangan = x.Keterangan,
                    ImageUrl = x.ImageUrl,
                    IsActive = x.IsActive,
                    JenisKelulusan = x.StatusId
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}
