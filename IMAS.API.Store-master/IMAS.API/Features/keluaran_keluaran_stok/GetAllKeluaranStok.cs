using IMAS.API.Shared.Domain.Store1;
using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    public static class GetAllKeluaranStok
    {
        public class Query : IRequest<DataGridResponse<Response>>
        {
            public DataGridRequest Request { get; set; } = new();
            public string? ViewType { get; set; }
            public int? CurrentUserId { get; set; }
            public int? StorEntitiId { get; set; }
            // Optionally filter by applicant's store
            public int? StorEntitiPemohonId { get; set; }
        }

        public class Response
        {
            public int Id { get; set; }
            public string NoRujukan { get; set; } = string.Empty;
            public DateTime TarikhMohon { get; set; }
            public DateTime? TarikhAmbil { get; set; }
            public string NamaPemohon { get; set; } = string.Empty;
            public string? Jabatan { get; set; }
            // Applicant store
            public int? StorEntitiPemohonId { get; set; }
            public string? StorEntitiPemohonNama { get; set; }
            // Issuing store
            public int StorEntitiId { get; set; }
            public string StorEntitiNama { get; set; } = string.Empty;
            public string? NamaPenerima { get; set; }
            public DateTime? TarikhTerima { get; set; }
            public string? VerifyBy { get; set; }
            public DateTime? VerifyDate { get; set; }
            public DateTime? ApproveDate { get; set; }
            public bool? StatusBungkus { get; set; }
            public int StatusId { get; set; }
            public bool IsActive { get; set; }
            public int DetailCount { get; set; }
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
                var query = _context.KeluaranStok
                    .Include(x => x.StorEntiti)
                    .Include(x => x.StorEntitiPemohon)
                    .Include(x => x.Details)
                    .AsQueryable();

                // Filter by issuing store
                if (request.StorEntitiId.HasValue)
                {
                    query = query.Where(x => x.StorEntitiId == request.StorEntitiId.Value);
                }

                // Filter by applicant's store
                if (request.StorEntitiPemohonId.HasValue)
                {
                    query = query.Where(x => x.StorEntitiPemohonId == request.StorEntitiPemohonId.Value);
                }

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
                    .ApplySearch(request.Request.SearchTerm, "NoRujukan", "NamaPemohon", "NamaPenerima", "StorEntiti.Nama")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                if (string.IsNullOrEmpty(request.Request.SortBy))
                {
                    query = query.OrderByDescending(x => x.TarikhMohon);
                }

                var mappedQuery = query.Select(x => new Response
                {
                    Id = x.Id,
                    NoRujukan = x.NoRujukan,
                    TarikhMohon = x.TarikhMohon,
                    TarikhAmbil = x.TarikhAmbil,
                    NamaPemohon = x.NamaPemohon,
                    Jabatan = x.Jabatan,
                    StorEntitiPemohonId = x.StorEntitiPemohonId,
                    StorEntitiPemohonNama = x.StorEntitiPemohon != null ? x.StorEntitiPemohon.Nama : null,
                    StorEntitiId = x.StorEntitiId,
                    StorEntitiNama = x.StorEntiti != null ? x.StorEntiti.Nama : string.Empty,
                    NamaPenerima = x.NamaPenerima,
                    TarikhTerima = x.TarikhTerima,
                    VerifyBy = x.VerifyBy,
                    VerifyDate = x.VerifyDate,
                    ApproveDate = x.ApproveDate,
                    StatusBungkus = x.StatusBungkus,
                    StatusId = x.StatusId,
                    IsActive = x.IsActive,
                    DetailCount = x.Details.Count(d => d.ISDELETED == false)
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}