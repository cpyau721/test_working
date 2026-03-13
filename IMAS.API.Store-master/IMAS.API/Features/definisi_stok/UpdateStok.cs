using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS.API.Shared.Services;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS.API.Features.definisi_stok
{
    public class UpdateStok
    {
        //public record Command(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string Jenama, string Model, int? JenisKelulusan, string? Komen) : IRequest<Response?>;
        //public record Response(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string Jenama, string Model);
        public record Command(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, int? JenisKelulusan, string? Komen, string? NewImageFilename, string? NewImageUrl, bool DeleteImage = false) : IRequest<Response?>;
        public record Response(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string? ImageUrl); 

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var entity = await context.Stok.FindAsync(new object[] { request.Id }, cancellationToken: cancellationToken);
                    if (entity == null)
                    {
                        return null;
                    }

                    // Handle image deletion
                    //if (request.DeleteImage && !string.IsNullOrEmpty(entity.ImageFilename))
                    //{
                    //    await _imageService.DeleteImageAsync(entity.ImageFilename);
                    //    entity.ImageFilename = null;
                    //    entity.ImageUrl = null;
                    //}

                    // Handle new image upload (image was already uploaded in controller)
                    //if (!string.IsNullOrEmpty(request.NewImageFilename))
                    //{
                    //    // Delete old image if exists
                    //    if (!string.IsNullOrEmpty(entity.ImageFilename))
                    //    {
                    //        await _imageService.DeleteImageAsync(entity.ImageFilename);
                    //    }

                    //    entity.ImageFilename = request.NewImageFilename;
                    //    entity.ImageUrl = request.NewImageUrl;
                    //}

                    entity.KategoriStokId = request.KategoriStokId;
                    entity.KodStok = request.KodStok;
                    entity.Nama = request.Nama;
                    entity.Keterangan = request.Keterangan;

                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.JenisKelulusan);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Definisi_Stok,
                        EntityId = entity.Id,
                        ActionType = actionType,
                        Comments = request.Komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return new Response(entity.Id, entity.KategoriStokId, entity.KodStok, entity.Nama, entity.Keterangan, entity.ImageUrl);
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
