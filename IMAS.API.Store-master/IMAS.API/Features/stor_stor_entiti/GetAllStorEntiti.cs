using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stor.stor_entiti
{
    public static class GetAllStorEntiti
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
            public int KategoriStorId { get; set; }
            public string KategoriStorKod { get; set; } = string.Empty;
            public string KategoriStorKeterangan { get; set; } = string.Empty;
            public string Kod { get; set; } = string.Empty;
            public string Nama { get; set; } = string.Empty;
            public string? Lokasi { get; set; }
            public string? Bandar { get; set; }
            public string? Negeri { get; set; }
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
                var query = _context.StorEntiti
                    .Include(x => x.KategoriStor)
                    .AsQueryable();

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
                    .ApplySearch(request.Request.SearchTerm, "Kod", "Nama", "Lokasi", "Bandar", "Negeri")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                var mappedQuery = query.Select(x => new Response
                {
                    Id = x.StorEntitiId,
                    KategoriStorId = x.KategoriStorId,
                    KategoriStorKod = x.KategoriStor.Kod,
                    KategoriStorKeterangan = x.KategoriStor.Keterangan,
                    Kod = x.Kod,
                    Nama = x.Nama,
                    Lokasi = x.Lokasi,
                    Bandar = x.Bandar,
                    Negeri = x.Negeri,
                    IsActive = x.IsActive,
                    JenisKelulusan = x.StatusId
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}