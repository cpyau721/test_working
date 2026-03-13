using IMAS.API.Shared.Domain.Store1;
using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stok.stok_entiti
{
    public static class GetAllStokEntiti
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
            public string KategoriStokDescription { get; set; } = string.Empty;
            public string Keterangan { get; set; } = string.Empty;
            public int? StokId { get; set; }
            public string? StokNama { get; set; }
            public int? KategoriStokId { get; set; }
            public int? StorEntitiId { get; set; }
            public string? StorEntitiNama { get; set; }
            public int? StokLokasiId { get; set; }
            public string? LokasiPenuh { get; set; }
            public bool? IsActive { get; set; }
            public int? JenisKelulusan { get; set; }
            // New properties
            public decimal? ParasMinima { get; set; }
            public decimal? ParasMaximum { get; set; }
            public decimal? ParasMohon { get; set; }
            public decimal JumlahTerimaan { get; set; }
            public decimal JumlahKeluaran { get; set; }
            public decimal BakiSemasa { get; set; }
            public decimal? HargaUnitAsal { get; set; }
            public decimal? HargaUnitTerkini { get; set; }
            public int? StatusStokId { get; set; }
            public string? StatusStokKod { get; set; }
            public string? StatusStokKeterangan { get; set; }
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
                // Build the query without the complex reflection
                var query = _context.StokEntiti
                    .Include(x => x.Stok)
                    .Include(x => x.StorEntiti)
                    .Include(x => x.StatusStok)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Seksyen)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Baris)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Rak)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Tingkat)
                    .Include(x => x.StokLokasi)
                        .ThenInclude(sl => sl.Petak)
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

                // Apply search - let's check what properties actually exist
                var searchProperties = new List<string> { "Stok.Nama", "Keterangan" };

                // Try to determine what properties exist on related entities
                if (_context.StorEntiti.Any())
                    searchProperties.Add("StorEntiti.Nama");

                // Add KategoriStok properties based on actual schema
                // Check the actual property names by looking at the first record
                var sampleKategoriStok = await _context.KategoriStok.FirstOrDefaultAsync(cancellationToken);
                if (sampleKategoriStok != null)
                {
                    var props = sampleKategoriStok.GetType().GetProperties();
                    if (props.Any(p => p.Name == "Klasifikasi"))
                        searchProperties.Add("KategoriStok.Klasifikasi");
                    else if (props.Any(p => p.Name == "Keterangan"))
                        searchProperties.Add("KategoriStok.Keterangan");
                    else if (props.Any(p => p.Name == "Kod"))
                        searchProperties.Add("KategoriStok.Kod");
                }

                query = query
                    .ApplySearch(request.Request.SearchTerm, searchProperties.ToArray())
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                // First, get the total count
                var totalRecords = await query.CountAsync(cancellationToken);

                // Then get the paged data
                var data = await query
                    .Select(x => new
                    {
                        x.Id,
                        x.Keterangan,
                        x.StokId,
                        x.Stok,
                        x.StorEntitiId,
                        x.StorEntiti,
                        x.StokLokasiId,
                        x.StokLokasi,
                        x.IsActive,
                        x.StatusId,
                        // New properties
                        x.ParasMinima,
                        x.ParasMaximum,
                        x.ParasMohon,
                        x.JumlahTerimaan,
                        x.JumlahKeluaran,
                        x.HargaUnitAsal,
                        x.HargaUnitTerkini,
                        x.StatusStokId,
                        x.StatusStok
                    })
                    .Skip((request.Request.Page - 1) * request.Request.PageSize)
                    .Take(request.Request.PageSize)
                    .ToListAsync(cancellationToken);

                // Now convert to Response objects
                var responses = data.Select(x => new Response
                {
                    Id = x.Id,
                    Keterangan = x.Keterangan,
                    StokId = x.StokId,
                    StokNama = x.Stok?.Nama,
                    KategoriStokId = x.Stok?.KategoriStokId,
                    StorEntitiId = x.StorEntitiId,
                    StorEntitiNama = x.StorEntiti?.Nama,
                    StokLokasiId = x.StokLokasiId,
                    LokasiPenuh = x.StokLokasi != null ?
                        $"{x.StokLokasi.Seksyen?.Kod}" +
                        $"{(x.StokLokasi.Baris != null ? "-" + x.StokLokasi.Baris.Kod : "")}" +
                        $"{(x.StokLokasi.Rak != null ? "-" + x.StokLokasi.Rak.Kod : "")}" +
                        $"{(x.StokLokasi.Tingkat != null ? "-" + x.StokLokasi.Tingkat.Kod : "")}" +
                        $"{(x.StokLokasi.Petak != null ? "-" + x.StokLokasi.Petak.Kod : "")}" : null,
                    IsActive = x.IsActive,
                    JenisKelulusan = x.StatusId,
                    // New properties
                    ParasMinima = x.ParasMinima,
                    ParasMaximum = x.ParasMaximum,
                    ParasMohon = x.ParasMohon,
                    JumlahTerimaan = x.JumlahTerimaan,
                    JumlahKeluaran = x.JumlahKeluaran,
                    BakiSemasa = x.JumlahTerimaan - x.JumlahKeluaran,
                    HargaUnitAsal = x.HargaUnitAsal,
                    HargaUnitTerkini = x.HargaUnitTerkini,
                    StatusStokId = x.StatusStokId,
                    StatusStokKod = x.StatusStok?.Kod,
                    StatusStokKeterangan = x.StatusStok?.Keterangan
                }).ToList();

                var totalPages = (int)Math.Ceiling((double)totalRecords / request.Request.PageSize);

                return new DataGridResponse<Response>
                {
                    Data = responses,
                    TotalRecords = totalRecords,
                    TotalPages = totalPages,
                    CurrentPage = request.Request.Page,
                    PageSize = request.Request.PageSize,
                    HasNextPage = request.Request.Page < totalPages,
                    HasPreviousPage = request.Request.Page > 1
                };
            }

            private string GetKategoriStokDescription(Definisi_KategoriStok? kategoriStok)
            {
                if (kategoriStok == null) return string.Empty;

                var kategoriStokType = kategoriStok.GetType();
                if (kategoriStokType.GetProperty("Klasifikasi") != null)
                    return (kategoriStokType.GetProperty("Klasifikasi")?.GetValue(kategoriStok) as string) ?? "";
                else if (kategoriStokType.GetProperty("Keterangan") != null)
                    return (kategoriStokType.GetProperty("Keterangan")?.GetValue(kategoriStok) as string) ?? "";
                else if (kategoriStokType.GetProperty("Kod") != null)
                    return (kategoriStokType.GetProperty("Kod")?.GetValue(kategoriStok) as string) ?? "";

                return string.Empty;
            }
        }
    }
}