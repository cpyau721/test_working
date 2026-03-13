using IMAS_API_Example.Shared.Extensions;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Models;
using MediatR;

namespace IMAS.API.Features.stok_terimaan_stok
{
    public class GetAllTerimaanStok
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
            public string NoRujukan { get; set; } = string.Empty;
            public string NamaPembekal { get; set; } = string.Empty;
            public string NoLO { get; set; } = string.Empty;
            public DateTime TarikhTerima { get; set; }
            public int StatusId { get; set; }
            public bool? IsApprove { get; set; }
        }

        public class Handler(MyStoreDbContext context) : IRequestHandler<Query, DataGridResponse<Response>>
        {
            public async Task<DataGridResponse<Response>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = context.TerimaanStok.AsQueryable();

                // Apply workflow filters based on ViewType
                switch (request.ViewType?.ToLower())
                {
                    case "review":
                        // Filtering for records needing review
                        query = query.Where(x => x.IsApprove == false && (x.StatusId == 2 || x.StatusId == 3));
                        break;

                    case "approve":
                        // Filtering for records needing approval
                        query = query.Where(x => (x.IsApprove == false || x.IsApprove == true) && (x.StatusId == 4 || x.StatusId == 5));
                        break;
                }

                // Apply search on relevant Stock Receipt fields
                query = query
                    .ApplySearch(request.Request.SearchTerm, "NoRujukan", "NamaPembekal", "NoLO")
                    .ApplySort(request.Request.SortBy, request.Request.SortDescending);

                var mappedQuery = query.Select(x => new Response
                {
                    Id = x.Id,
                    NoRujukan = x.NoRujukan,
                    NamaPembekal = x.NamaPembekal,
                    NoLO = x.NoLO,
                    TarikhTerima = x.TarikhTerima,
                    StatusId = x.StatusId,
                    IsApprove = x.IsApprove
                });

                return await mappedQuery.ToDataGridResponseAsync(request.Request);
            }
        }
    }
}