using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    /// <summary>
    /// Get available stocks for a specific store (used in "Pilih Stok" modal)
    /// </summary>
    public static class GetAvailableStokByStore
    {
        public class Query : IRequest<DataGridResponse<Response>>
        {
            public int StorEntitiId { get; set; }
            public DataGridRequest Request { get; set; } = new();
        }

        public class Response
        {
            public int StokEntitiId { get; set; }
            public string KodStok { get; set; } = string.Empty;
            public string NamaStok { get; set; } = string.Empty;
            public string? Keterangan { get; set; }
            public decimal BakiSemasa { get; set; }
            public string? UnitUkuran { get; set; }
            public string? LokasiPenuh { get; set; }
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
                var query = _context.StokEntiti
                    .Include(x => x.Stok)
                        .ThenInclude(s => s!.KategoriStok)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(l => l!.Seksyen)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(l => l!.Baris)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(l => l!.Rak)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(l => l!.Tingkat)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(l => l!.Petak)
                    .Where(x => x.StorEntitiId == request.StorEntitiId &&
                               x.ISDELETED == false &&
                               x.IsActive == true &&
                               (x.BakiSemasa) > 0) // Only stocks with positive balance
                    .AsQueryable();

                query = query
                    .ApplySearch(request.Request.SearchTerm, "Stok.Nama", "Keterangan")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                // Default sort by Stok.Nama if no sort specified
                if (string.IsNullOrEmpty(request.Request.SortBy))
                {
                    query = query.OrderBy(x => x.Stok!.Nama);
                }

                var mappedQuery = query.Select(x => new Response
                {
                    StokEntitiId = x.Id,
                    KodStok = x.Stok != null ? x.Stok.Nama.Substring(0, Math.Min(x.Stok.Nama.Length, 10)) : string.Empty,
                    NamaStok = x.Stok != null ? x.Stok.Nama : string.Empty,
                    Keterangan = x.Keterangan,
                    BakiSemasa = x.BakiSemasa,
                    UnitUkuran = null, // Can be added later if UnitUkuran is linked
                    LokasiPenuh = x.StokLokasi != null ?
                        (x.StokLokasi.Seksyen != null ? x.StokLokasi.Seksyen.Kod : "") +
                        (x.StokLokasi.Baris != null ? "-" + x.StokLokasi.Baris.Kod : "") +
                        (x.StokLokasi.Rak != null ? "-" + x.StokLokasi.Rak.Kod : "") +
                        (x.StokLokasi.Tingkat != null ? "-" + x.StokLokasi.Tingkat.Kod : "") +
                        (x.StokLokasi.Petak != null ? "-" + x.StokLokasi.Petak.Kod : "")
                        : null
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}
