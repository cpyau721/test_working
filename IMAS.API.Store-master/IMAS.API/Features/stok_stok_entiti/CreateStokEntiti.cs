using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stok.stok_entiti
{
    public static class CreateStokEntiti
    {
        public record Command(
            string Keterangan,
            int StokId,
            int? StorEntitiId,
            // Location details - will create StokLokasi
            int LokasiSeksyenId,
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
            DateTime? TarikhProduksi,
            DateTime? TarikhLuput,
            int? StatusStokId) : IRequest<Result<Response>>;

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

        public record Result<T>
        {
            public bool IsSuccess { get; private set; }
            public T? Value { get; private set; }
            public object? Error { get; private set; }

            private Result() { }

            public static Result<T> Success(T value) => new()
            {
                IsSuccess = true,
                Value = value
            };

            public static Result<T> ValidationFailure(string errorMessage) => new()
            {
                IsSuccess = false,
                Error = new { error = errorMessage }
            };

            public static Result<T> Failure(string errorCode, string errorMessage) => new()
            {
                IsSuccess = false,
                Error = new
                {
                    code = errorCode,
                    error = errorMessage
                }
            };
        }

        public class Validator : AbstractValidator<Command>
        {
            private readonly MyStoreDbContext _context;
            public Validator(MyStoreDbContext context)
            {
                _context = context;

                RuleFor(x => x.Keterangan)
                    .NotEmpty().WithMessage("Keterangan diperlukan")
                    .MaximumLength(500).WithMessage("Keterangan maksimum 500 aksara");

                //When(x => x.StokId.HasValue, () => {
                //    RuleFor(x => x.StokId!.Value)
                //        .GreaterThan(0).WithMessage("Stok ID mesti positif")
                //        .MustAsync(CheckStokExists).WithMessage("Stok tidak wujud");
                //});

                When(x => x.StorEntitiId.HasValue, () => {
                    RuleFor(x => x.StorEntitiId!.Value)
                        .GreaterThan(0).WithMessage("Stor Entiti ID mesti positif")
                        .MustAsync(CheckStorEntitiExists).WithMessage("Stor Entiti tidak wujud");
                });

                // Location validation
                RuleFor(x => x.LokasiSeksyenId)
                    .GreaterThan(0).WithMessage("Lokasi Seksyen diperlukan")
                    .MustAsync(CheckLokasiSeksyenExists).WithMessage("Lokasi Seksyen tidak wujud");

                When(x => x.LokasiBarisId.HasValue, () => {
                    RuleFor(x => x.LokasiBarisId!.Value)
                        .GreaterThan(0).WithMessage("Lokasi Baris ID mesti positif")
                        .MustAsync(CheckLokasiBarisExists).WithMessage("Lokasi Baris tidak wujud");
                });

                When(x => x.LokasiRakId.HasValue, () => {
                    RuleFor(x => x.LokasiRakId!.Value)
                        .GreaterThan(0).WithMessage("Lokasi Rak ID mesti positif")
                        .MustAsync(CheckLokasiRakExists).WithMessage("Lokasi Rak tidak wujud");
                });

                When(x => x.LokasiTingkatId.HasValue, () => {
                    RuleFor(x => x.LokasiTingkatId!.Value)
                        .GreaterThan(0).WithMessage("Lokasi Tingkat ID mesti positif")
                        .MustAsync(CheckLokasiTingkatExists).WithMessage("Lokasi Tingkat tidak wujud");
                });

                When(x => x.LokasiPetakId.HasValue, () => {
                    RuleFor(x => x.LokasiPetakId!.Value)
                        .GreaterThan(0).WithMessage("Lokasi Petak ID mesti positif")
                        .MustAsync(CheckLokasiPetakExists).WithMessage("Lokasi Petak tidak wujud");
                });

                // New properties validation
                RuleFor(x => x.ParasMinima)
                    .GreaterThanOrEqualTo(0).WithMessage("Paras minima mesti positif atau sifar")
                    .When(x => x.ParasMinima.HasValue);

                RuleFor(x => x.ParasMaximum)
                    .GreaterThanOrEqualTo(0).WithMessage("Paras maksimum mesti positif atau sifar")
                    .When(x => x.ParasMaximum.HasValue);

                RuleFor(x => x.ParasMohon)
                    .GreaterThanOrEqualTo(0).WithMessage("Paras mohon mesti positif atau sifar")
                    .When(x => x.ParasMohon.HasValue);

                RuleFor(x => x.JumlahTerimaan)
                    .GreaterThanOrEqualTo(0).WithMessage("Jumlah terimaan mesti positif atau sifar");

                RuleFor(x => x.JumlahKeluaran)
                    .GreaterThanOrEqualTo(0).WithMessage("Jumlah keluaran mesti positif atau sifar");

                RuleFor(x => x.HargaUnitAsal)
                    .GreaterThanOrEqualTo(0).WithMessage("Harga unit asal mesti positif atau sifar")
                    .When(x => x.HargaUnitAsal.HasValue);

                RuleFor(x => x.HargaUnitTerkini)
                    .GreaterThanOrEqualTo(0).WithMessage("Harga unit terkini mesti positif atau sifar")
                    .When(x => x.HargaUnitTerkini.HasValue);

                // Validate ParasMinima <= ParasMaximum when both exist
                RuleFor(x => x)
                    .Must(x => !x.ParasMinima.HasValue || !x.ParasMaximum.HasValue || x.ParasMinima <= x.ParasMaximum)
                    .WithMessage("Paras minima tidak boleh melebihi paras maksimum");

                // Check if this location combination already exists and is not used
                RuleFor(x => x)
                    .MustAsync(CheckLocationCombinationAvailable).WithMessage("Kombinasi lokasi ini sudah digunakan");
            }

            private async Task<bool> CheckKategoriStokExists(int kategoriStokId, CancellationToken token)
            {
                return await _context.KategoriStok
                    .AsNoTracking()
                    .Where(x => x.Id == kategoriStokId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckStokExists(int stokId, CancellationToken token)
            {
                return await _context.Stok
                    .AsNoTracking()
                    .Where(x => x.Id == stokId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckStorEntitiExists(int storEntitiId, CancellationToken token)
            {
                return await _context.StorEntiti
                    .AsNoTracking()
                    .Where(x => x.StorEntitiId == storEntitiId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLokasiSeksyenExists(int lokasiSeksyenId, CancellationToken token)
            {
                return await _context.LokasiSeksyen
                    .AsNoTracking()
                    .Where(x => x.Id == lokasiSeksyenId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLokasiBarisExists(int lokasiBarisId, CancellationToken token)
            {
                return await _context.LokasiBaris
                    .AsNoTracking()
                    .Where(x => x.Id == lokasiBarisId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLokasiRakExists(int lokasiRakId, CancellationToken token)
            {
                return await _context.LokasiRak
                    .AsNoTracking()
                    .Where(x => x.Id == lokasiRakId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLokasiTingkatExists(int lokasiTingkatId, CancellationToken token)
            {
                return await _context.LokasiTingkat
                    .AsNoTracking()
                    .Where(x => x.Id == lokasiTingkatId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLokasiPetakExists(int lokasiPetakId, CancellationToken token)
            {
                return await _context.LokasiPetak
                    .AsNoTracking()
                    .Where(x => x.Id == lokasiPetakId && x.ISDELETED == false)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckLocationCombinationAvailable(Command command, CancellationToken token)
            {
                // Perlu tambah storEntitiId dalam pemeriksaan jika perlu
                var existingStokLokasi = await _context.StokLokasi
                    .Where(x => x.LokasiStorEntitiId == command.StorEntitiId &&
                               x.LokasiSeksyenId == command.LokasiSeksyenId &&
                               x.LokasiBarisId == command.LokasiBarisId &&
                               x.LokasiRakId == command.LokasiRakId &&
                               x.LokasiTingkatId == command.LokasiTingkatId &&
                               x.LokasiPetakId == command.LokasiPetakId &&
                               x.ISDELETED == false)
                    .FirstOrDefaultAsync(token);

                // If no StokLokasi exists, the location is available
                if (existingStokLokasi == null)
                    return true;

                // Check if this StokLokasi is already linked to an active StokEntiti
                var linkedStokEntiti = await _context.StokEntiti
                    .Where(x => x.StokLokasiId == existingStokLokasi.Id && x.ISDELETED == false)
                    .FirstOrDefaultAsync(token);

                // If no active StokEntiti is linked to this StokLokasi, it's available
                if (linkedStokEntiti == null)
                    return true;

                // Otherwise, the location is already in use
                return false;
            }
        }

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Result<Response>>
        {
            private readonly IValidator<Command> validator = new Validator(context);

            public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
            {
                var validationResult = await validator.ValidateAsync(request, cancellationToken);
                if (!validationResult.IsValid)
                {
                    return Result<Response>.ValidationFailure(validationResult.ToString());
                }

                using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
                try
                {
                    // First, check if a StokLokasi with this combination already exists (unused)
                    var existingStokLokasi = await context.StokLokasi
                        .Where(x => x.LokasiSeksyenId == request.LokasiSeksyenId &&
                                   x.LokasiBarisId == request.LokasiBarisId &&
                                   x.LokasiRakId == request.LokasiRakId &&
                                   x.LokasiTingkatId == request.LokasiTingkatId &&
                                   x.LokasiPetakId == request.LokasiPetakId &&
                                   x.ISDELETED == false)
                        .FirstOrDefaultAsync(cancellationToken);

                    Stok_StokLokasi stokLokasi;

                    if (existingStokLokasi != null)
                    {
                        // Check if this StokLokasi is already linked to an active StokEntiti
                        var linkedStokEntiti = await context.StokEntiti
                            .Where(x => x.StokLokasiId == existingStokLokasi.Id && x.ISDELETED == false)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (linkedStokEntiti == null)
                        {
                            // Reuse existing StokLokasi (not linked to any active StokEntiti)
                            stokLokasi = existingStokLokasi;
                        }
                        else
                        {
                            // Location is already in use, create new StokLokasi
                            stokLokasi = new Stok_StokLokasi
                            {
                                LokasiSeksyenId = request.LokasiSeksyenId,
                                LokasiBarisId = request.LokasiBarisId,
                                LokasiRakId = request.LokasiRakId,
                                LokasiTingkatId = request.LokasiTingkatId,
                                LokasiPetakId = request.LokasiPetakId
                            };

                            stokLokasi.SetCreated("StoreUser");
                            context.StokLokasi.Add(stokLokasi);
                            await context.SaveChangesAsync(cancellationToken);
                        }
                    }
                    else
                    {
                        // Create new StokLokasi
                        stokLokasi = new Stok_StokLokasi
                        {
                            LokasiSeksyenId = request.LokasiSeksyenId,
                            LokasiBarisId = request.LokasiBarisId,
                            LokasiRakId = request.LokasiRakId,
                            LokasiTingkatId = request.LokasiTingkatId,
                            LokasiPetakId = request.LokasiPetakId
                        };

                        stokLokasi.SetCreated("StoreUser");
                        context.StokLokasi.Add(stokLokasi);
                        await context.SaveChangesAsync(cancellationToken);
                    }

                    // Now create the StokEntiti
                    var stokEntiti = new Stok_StokEntiti
                    {
                        Keterangan = request.Keterangan,
                        StokId = request.StokId,
                        StorEntitiId = request.StorEntitiId,
                        StokLokasiId = stokLokasi.Id, // Link to the StokLokasi
                        StatusId = 1,
                        IsActive = false,
                        // New properties
                        ParasMinima = request.ParasMinima,
                        ParasMaximum = request.ParasMaximum,
                        ParasMohon = request.ParasMohon,
                        JumlahTerimaan = request.JumlahTerimaan,
                        JumlahKeluaran = request.JumlahKeluaran,
                        HargaUnitAsal = request.HargaUnitAsal,
                        HargaUnitTerkini = request.HargaUnitTerkini,
                        StatusStokId = request.StatusStokId,
                        TarikhProduksi = request.TarikhProduksi,
                        TarikhLuput = request.TarikhLuput
                    };

                    stokEntiti.SetCreated("StoreUser");
                    context.StokEntiti.Add(stokEntiti);
                    await context.SaveChangesAsync(cancellationToken);

                    // Load all related entities for response
                    //  await context.Entry(stokEntiti);

                    //if (stokEntiti.StokId.HasValue)
                    //{
                    //    await context.Entry(stokEntiti)
                    //        .Reference(e => e.Stok)
                    //        .LoadAsync(cancellationToken);
                    //}
                    await context.Entry(stokEntiti)
                            .Reference(e => e.Stok)
                            .LoadAsync(cancellationToken);

                    if (stokEntiti.StorEntitiId.HasValue)
                    {
                        await context.Entry(stokEntiti)
                            .Reference(e => e.StorEntiti)
                            .LoadAsync(cancellationToken);
                    }

                    // Load StokLokasi with all location details
                    await context.Entry(stokLokasi)
                        .Reference(sl => sl.Seksyen)
                        .LoadAsync(cancellationToken);

                    if (stokLokasi.LokasiBarisId.HasValue)
                        await context.Entry(stokLokasi)
                            .Reference(sl => sl.Baris)
                            .LoadAsync(cancellationToken);

                    if (stokLokasi.LokasiRakId.HasValue)
                        await context.Entry(stokLokasi)
                            .Reference(sl => sl.Rak)
                            .LoadAsync(cancellationToken);

                    if (stokLokasi.LokasiTingkatId.HasValue)
                        await context.Entry(stokLokasi)
                            .Reference(sl => sl.Tingkat)
                            .LoadAsync(cancellationToken);

                    if (stokLokasi.LokasiPetakId.HasValue)
                        await context.Entry(stokLokasi)
                            .Reference(sl => sl.Petak)
                            .LoadAsync(cancellationToken);

                    // Load StatusStok if set
                    if (stokEntiti.StatusStokId.HasValue)
                        await context.Entry(stokEntiti)
                            .Reference(e => e.StatusStok)
                            .LoadAsync(cancellationToken);

                    // Create approval log
                    var initialLog = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Stok_StokEntiti,
                        EntityId = stokEntiti.Id,
                        ActionType = StatusTypeEnum.Draft,
                        Comments = "Rekod Stok Entiti dicipta",
                        SYSDATECREATED = DateTime.Now
                    };

                    initialLog.SetCreated("StoreUser");
                    context.ApprovalLogs.Add(initialLog);
                    await context.SaveChangesAsync(cancellationToken);

                    // Get KategoriStok description

                    await transaction.CommitAsync(cancellationToken);

                    var response = new Response(
                        stokEntiti.Id,
                        stokEntiti.Keterangan,
                        stokEntiti.StokId,
                        stokEntiti.Stok?.Nama,
                        stokEntiti.StorEntitiId,
                        stokEntiti.StorEntiti?.Nama,
                        stokLokasi.Id,
                        stokLokasi.KodLokasiPenuh ?? string.Empty,
                        stokEntiti.ParasMinima,
                        stokEntiti.ParasMaximum,
                        stokEntiti.ParasMohon,
                        stokEntiti.JumlahTerimaan,
                        stokEntiti.JumlahKeluaran,
                        stokEntiti.HargaUnitAsal,
                        stokEntiti.HargaUnitTerkini,
                        stokEntiti.BakiSemasa,
                        stokEntiti.StatusStokId,
                        stokEntiti.StatusStok?.Kod,
                        stokEntiti.StatusStok?.Keterangan);

                    return Result<Response>.Success(response);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<Response>.Failure("CREATE_ERROR", $"Gagal mencipta Stok Entiti: {ex.Message}");
                }
            }
        }
    }
}