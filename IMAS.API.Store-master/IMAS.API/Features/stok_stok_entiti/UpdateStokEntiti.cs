using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stok.stok_entiti
{
    public static class UpdateStokEntiti
    {
        public record Command(
            int Id,
            int StokId,
            string Keterangan,
            int? StorEntitiId,
            // Location details - will update or create new StokLokasi
            int? LokasiSeksyenId,
            int? LokasiBarisId,
            int? LokasiRakId,
            int? LokasiTingkatId,
            int? LokasiPetakId,
            // New properties
            decimal? ParasMinima,
            decimal? ParasMaximum,
            decimal? ParasMohon,
            decimal JumlahTerimaan,
            decimal JumlahKeluaran,
            decimal? HargaUnitAsal,
            decimal? HargaUnitTerkini,
            int? jenisKelulusan,
            string? komen,
            int? StatusStokId) : IRequest<Response?>;

        public record Response(
            int Id,
            string Keterangan,
            int StokId,
            string? StokNama,
            int? StorEntitiId,
            string? StorEntitiNama,
            int StokLokasiId,
            string LokasiPenuh,
            // New properties
            decimal? ParasMinima,
            decimal? ParasMaximum,
            decimal? ParasMohon,
            decimal JumlahTerimaan,
            decimal JumlahKeluaran,
            decimal? HargaUnitAsal,
            decimal? HargaUnitTerkini,
            decimal BakiSemasa,
            int? StatusStokId,
            string? StatusStokKod,
            string? StatusStokKeterangan);

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Response?>
        {
            public async Task<Response?> Handle(Command request, CancellationToken cancellationToken)
            {
                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    var StokEntiti = await context.StokEntiti
                        .Include(x => x.StokLokasi)
                        .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                    if (StokEntiti == null)
                    {
                        return null;
                    }

                    // Validate KategoriStok exists
                    //var kategoriStokExists = await context.KategoriStok
                    //    .AnyAsync(x => x.Id == request.KategoriStokId && x.ISDELETED == false, cancellationToken);

                    //    if (!stokExists)
                    //    {
                    //        return null;
                    //    }
                    //}

                    // Validate StorEntiti if provided
                    if (request.StorEntitiId.HasValue)
                    {
                        var storEntitiExists = await context.StorEntiti
                            .AnyAsync(x => x.StorEntitiId == request.StorEntitiId.Value && x.ISDELETED == false, cancellationToken);

                        if (!storEntitiExists)
                        {
                            return null;
                        }
                    }

                    // Validate location exists
                    var lokasiSeksyenExists = await context.LokasiSeksyen
                        .AnyAsync(x => x.Id == request.LokasiSeksyenId && x.ISDELETED == false, cancellationToken);

                    if (!lokasiSeksyenExists)
                    {
                        return null;
                    }

                    // Validate new properties
                    if (request.ParasMinima.HasValue && request.ParasMinima < 0)
                        return null;

                    if (request.ParasMaximum.HasValue && request.ParasMaximum < 0)
                        return null;

                    if (request.ParasMohon.HasValue && request.ParasMohon < 0)
                        return null;

                    if (request.JumlahTerimaan < 0 || request.JumlahKeluaran < 0)
                        return null;

                    if (request.HargaUnitAsal.HasValue && request.HargaUnitAsal < 0)
                        return null;

                    if (request.HargaUnitTerkini.HasValue && request.HargaUnitTerkini < 0)
                        return null;

                    // Validate ParasMinima <= ParasMaximum when both exist
                    if (request.ParasMinima.HasValue && request.ParasMaximum.HasValue &&
                        request.ParasMinima > request.ParasMaximum)
                    {
                        return null;
                    }

                    // Check if location combination is available (if it's different from current)
                    bool locationChanged = StokEntiti.StokLokasi == null ||
                        StokEntiti.StokLokasi.LokasiStorEntitiId != request.StorEntitiId ||
                        StokEntiti.StokLokasi.LokasiSeksyenId != request.LokasiSeksyenId ||
                        StokEntiti.StokLokasi.LokasiBarisId != request.LokasiBarisId ||
                        StokEntiti.StokLokasi.LokasiRakId != request.LokasiRakId ||
                        StokEntiti.StokLokasi.LokasiTingkatId != request.LokasiTingkatId ||
                        StokEntiti.StokLokasi.LokasiPetakId != request.LokasiPetakId;

                    if (locationChanged)
                    {
                        // Check if the new location combination is already used by another StokEntiti
                        var existingStokLokasi = await context.StokLokasi
                            .Where(x => x.LokasiStorEntitiId == request.StorEntitiId &&
                                       x.LokasiSeksyenId == request.LokasiSeksyenId &&
                                       x.LokasiBarisId == request.LokasiBarisId &&
                                       x.LokasiRakId == request.LokasiRakId &&
                                       x.LokasiTingkatId == request.LokasiTingkatId &&
                                       x.LokasiPetakId == request.LokasiPetakId &&
                                       x.ISDELETED == false)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (existingStokLokasi != null)
                        {
                            // Check if this StokLokasi is already linked to another active StokEntiti
                            var linkedStokEntiti = await context.StokEntiti
                                .Where(x => x.StokLokasiId == existingStokLokasi.Id &&
                                         x.Id != StokEntiti.Id &&
                                         x.ISDELETED == false)
                                .FirstOrDefaultAsync(cancellationToken);

                            if (linkedStokEntiti != null)
                            {
                                // Location is already used by another StokEntiti
                                return null;
                            }
                        }
                    }

                    // Update StokEntiti fields
                    StokEntiti.StokId = request.StokId;
                    StokEntiti.Keterangan = request.Keterangan;
                    StokEntiti.StorEntitiId = request.StorEntitiId;

                    // Update new properties
                    StokEntiti.ParasMinima = request.ParasMinima;
                    StokEntiti.ParasMaximum = request.ParasMaximum;
                    StokEntiti.ParasMohon = request.ParasMohon;
                    StokEntiti.JumlahTerimaan = request.JumlahTerimaan;
                    StokEntiti.JumlahKeluaran = request.JumlahKeluaran;
                    StokEntiti.HargaUnitAsal = request.HargaUnitAsal;
                    StokEntiti.HargaUnitTerkini = request.HargaUnitTerkini;
                    if (request.StatusStokId.HasValue)
                        StokEntiti.StatusStokId = request.StatusStokId;


                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.jenisKelulusan);

                    StokEntiti.StatusId = statusId;
                    StokEntiti.IsActive = isActive;

                    // Handle StokLokasi update
                    if (locationChanged)
                    {
                        // Find or create new StokLokasi
                        var existingStokLokasi = await context.StokLokasi
                            .Where(x => x.LokasiStorEntitiId == request.StorEntitiId &&
                                       x.LokasiSeksyenId == request.LokasiSeksyenId &&
                                       x.LokasiBarisId == request.LokasiBarisId &&
                                       x.LokasiRakId == request.LokasiRakId &&
                                       x.LokasiTingkatId == request.LokasiTingkatId &&
                                       x.LokasiPetakId == request.LokasiPetakId &&
                                       x.ISDELETED == false)
                            .FirstOrDefaultAsync(cancellationToken);

                        Stok_StokLokasi newStokLokasi;

                        if (existingStokLokasi != null)
                        {
                            // Check if this StokLokasi is already linked to another active StokEntiti
                            var linkedStokEntiti = await context.StokEntiti
                                .Where(x => x.StokLokasiId == existingStokLokasi.Id &&
                                         x.Id != StokEntiti.Id &&
                                         x.ISDELETED == false)
                                .FirstOrDefaultAsync(cancellationToken);

                            if (linkedStokEntiti == null)
                            {
                                // Use existing StokLokasi (not linked to any other active StokEntiti)
                                newStokLokasi = existingStokLokasi;
                            }
                            else
                            {
                                // Create new StokLokasi
                                newStokLokasi = new Stok_StokLokasi
                                {
                                    LokasiStorEntitiId = request.StorEntitiId,
                                    LokasiSeksyenId = request.LokasiSeksyenId,
                                    LokasiBarisId = request.LokasiBarisId,
                                    LokasiRakId = request.LokasiRakId,
                                    LokasiTingkatId = request.LokasiTingkatId,
                                    LokasiPetakId = request.LokasiPetakId
                                };

                                newStokLokasi.SetCreated("StoreUser");
                                context.StokLokasi.Add(newStokLokasi);
                                await context.SaveChangesAsync(cancellationToken);
                            }
                        }
                        else
                        {
                            // Create new StokLokasi
                            newStokLokasi = new Stok_StokLokasi
                            {
                                LokasiStorEntitiId = request.StorEntitiId,
                                LokasiSeksyenId = request.LokasiSeksyenId,
                                LokasiBarisId = request.LokasiBarisId,
                                LokasiRakId = request.LokasiRakId,
                                LokasiTingkatId = request.LokasiTingkatId,
                                LokasiPetakId = request.LokasiPetakId
                            };

                            newStokLokasi.SetCreated("StoreUser");
                            context.StokLokasi.Add(newStokLokasi);
                            await context.SaveChangesAsync(cancellationToken);
                        }

                        // Link to new StokLokasi
                        StokEntiti.StokLokasiId = newStokLokasi.Id;
                    }
                    else if (StokEntiti.StokLokasi != null)
                    {
                        // Update existing StokLokasi with new values (in case of partial updates)
                        StokEntiti.StokLokasi.LokasiStorEntitiId = request.StorEntitiId;
                        StokEntiti.StokLokasi.LokasiSeksyenId = request.LokasiSeksyenId;
                        StokEntiti.StokLokasi.LokasiBarisId = request.LokasiBarisId;
                        StokEntiti.StokLokasi.LokasiRakId = request.LokasiRakId;
                        StokEntiti.StokLokasi.LokasiTingkatId = request.LokasiTingkatId;
                        StokEntiti.StokLokasi.LokasiPetakId = request.LokasiPetakId;
                        StokEntiti.StokLokasi.SetModified("StoreUser");
                    }

                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Stok_StokEntiti,
                        EntityId = StokEntiti.Id,
                        ActionType = actionType,
                        Comments = request.komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "STORE User"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    // Load all related entities for response
                    //if (StokEntiti.StokId)
                    //{
                        
                    //}
                    await context.Entry(StokEntiti)
                            .Reference(e => e.Stok)
                            .LoadAsync(cancellationToken);

                    if (StokEntiti.StorEntitiId.HasValue)
                    {
                        await context.Entry(StokEntiti)
                            .Reference(e => e.StorEntiti)
                            .LoadAsync(cancellationToken);
                    }

                    // Load StokLokasi with location details
                    var stokLokasi = await context.StokLokasi
                        .Include(sl => sl.Seksyen)
                        .Include(sl => sl.Baris)
                        .Include(sl => sl.Rak)
                        .Include(sl => sl.Tingkat)
                        .Include(sl => sl.Petak)
                        .FirstOrDefaultAsync(sl => sl.Id == StokEntiti.StokLokasiId, cancellationToken);

                    // Load StatusStok if set
                    if (StokEntiti.StatusStokId.HasValue)
                        await context.Entry(StokEntiti)
                            .Reference(e => e.StatusStok)
                            .LoadAsync(cancellationToken);

                    return new Response(
                        StokEntiti.Id,
                        StokEntiti.Keterangan,
                        StokEntiti.StokId,
                        StokEntiti.Stok?.Nama,
                        StokEntiti.StorEntitiId,
                        StokEntiti.StorEntiti?.Nama,
                        stokLokasi?.Id ?? 0,
                        stokLokasi?.KodLokasiPenuh ?? string.Empty,
                        StokEntiti.ParasMinima,
                        StokEntiti.ParasMaximum,
                        StokEntiti.ParasMohon,
                        StokEntiti.JumlahTerimaan,
                        StokEntiti.JumlahKeluaran,
                        StokEntiti.HargaUnitAsal,
                        StokEntiti.HargaUnitTerkini,
                        StokEntiti.BakiSemasa,
                        StokEntiti.StatusStokId,
                        StokEntiti.StatusStok?.Kod,
                        StokEntiti.StatusStok?.Keterangan);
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