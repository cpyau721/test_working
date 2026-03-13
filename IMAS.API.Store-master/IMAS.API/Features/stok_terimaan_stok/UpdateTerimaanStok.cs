using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_terimaan_stok
{
    public class UpdateTerimaanStok
    {
        public record Command(
            int Id,
            string NamaKakitangan,
            string NamaPembekal,
            string? Catatan,
            int? jenisKelulusan,
            string? komen,
            List<DetailCommand> Details) : IRequest<Response?>;

        public record DetailCommand(int? Id, int StokEntitiId, decimal Kuantiti, decimal HargaPerUnit);
        public record Response(int Id, string NoRujukan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var entity = await context.TerimaanStok
                        .Include(x => x.TerimaanStokDetails)
                        .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                    if (entity == null) return null;

                    entity.NamaKakitangan = request.NamaKakitangan;
                    entity.NamaPembekal = request.NamaPembekal;
                    entity.Catatan = request.Catatan;

                    // Update Details: Simple approach is to clear and re-add
                    context.TerimaanStokDetail.RemoveRange(entity.TerimaanStokDetails);
                    entity.TerimaanStokDetails = request.Details.Select(d => new Stok_TerimaanStokDetail
                    {
                        StokEntitiId = d.StokEntitiId,
                        Kuantiti = d.Kuantiti,
                        HargaPerUnit = d.HargaPerUnit,
                        JumlahHarga = d.Kuantiti * d.HargaPerUnit,
                        TerimaanStokDetailGuid = Guid.NewGuid()
                    }).ToList();

                    // Workflow logic (Same as template)
                    var actionType = StatusTypeEnum.Draft;
                    if (request.jenisKelulusan.HasValue)
                    {
                        entity.StatusId = request.jenisKelulusan.Value; // Simplified map logic
                        actionType = (StatusTypeEnum)request.jenisKelulusan.Value;
                    }

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Stok_TerimaanStok,
                        EntityId = entity.Id,
                        ActionType = actionType,
                        Comments = request.komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);
                    return new Response(entity.Id, entity.NoRujukan);
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    throw;
                }
            }
        }
    }
}