using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    public static class CreateKeluaranStok
    {
        public record Command(
            DateTime TarikhMohon,
            DateTime? TarikhAmbil,
            int? PemohonId,
            string NamaPemohon,
            string? Jabatan,
            string? Jawatan,
            // Applicant's own store
            int? StorEntitiPemohonId,
            // Issuing store
            int StorEntitiId,
            int? PenerimaId,
            string? NamaPenerima,
            string? TujuanCatatan,
            string? CatatanPengeluar,
            bool? StatusBungkus,
            List<DetailCommand> Details) : IRequest<Result<Response>>;

        public record DetailCommand(
            int StokEntitiId,
            decimal KuantitiMinta,
            string? MeasurementCode,
            string? Catatan,
            string? CatatanPengeluar,
            int? StoreId);

        public record Response(
            int Id,
            string NoRujukan,
            DateTime TarikhMohon,
            DateTime? TarikhAmbil,
            string NamaPemohon,
            string? Jabatan,
            string? Jawatan,
            int? StorEntitiPemohonId,
            int StorEntitiId,
            string StorEntitiNama,
            string? NamaPenerima,
            string? TujuanCatatan,
            string? CatatanPengeluar,
            bool? StatusBungkus,
            List<DetailResponse> Details);

        public record DetailResponse(
            int Id,
            int StokEntitiId,
            string? KodStok,
            string? NamaStok,
            decimal KuantitiMinta,
            decimal? KuantitiLulus,
            decimal? KuantitiTerima,
            decimal BakiSemasa,
            decimal? UnitPrice,
            decimal? TotalPrice,
            string? MeasurementCode,
            string? Catatan,
            string? CatatanPengeluar,
            int? Status);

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

                RuleFor(x => x.NamaPemohon)
                    .NotEmpty().WithMessage("Nama Pemohon diperlukan")
                    .MaximumLength(200).WithMessage("Nama Pemohon maksimum 200 aksara");

                RuleFor(x => x.TarikhMohon)
                    .NotEmpty().WithMessage("Tarikh Mohon diperlukan");

                RuleFor(x => x.StorEntitiId)
                    .GreaterThan(0).WithMessage("Lokasi Stor Pengeluar diperlukan")
                    .MustAsync(CheckStorEntitiExists).WithMessage("Lokasi Stor Pengeluar tidak wujud");

                RuleFor(x => x.StorEntitiPemohonId)
                    .MustAsync(CheckStorEntitiPemohonExists)
                    .When(x => x.StorEntitiPemohonId.HasValue)
                    .WithMessage("Lokasi Stor Pemohon tidak wujud");

                RuleFor(x => x.Jabatan)
                    .MaximumLength(200).WithMessage("Jabatan maksimum 200 aksara");

                RuleFor(x => x.Jawatan)
                    .MaximumLength(200).WithMessage("Jawatan maksimum 200 aksara");

                RuleFor(x => x.NamaPenerima)
                    .MaximumLength(200).WithMessage("Nama Penerima maksimum 200 aksara");

                RuleFor(x => x.TujuanCatatan)
                    .MaximumLength(1000).WithMessage("Tujuan/Catatan maksimum 1000 aksara");

                RuleFor(x => x.CatatanPengeluar)
                    .MaximumLength(1000).WithMessage("Catatan Pengeluar maksimum 1000 aksara");

                RuleFor(x => x.Details)
                    .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");

                RuleForEach(x => x.Details).ChildRules(detail =>
                {
                    detail.RuleFor(d => d.StokEntitiId)
                        .GreaterThan(0).WithMessage("Stok Entiti diperlukan");

                    detail.RuleFor(d => d.KuantitiMinta)
                        .GreaterThan(0).WithMessage("Kuantiti minta mesti lebih daripada 0");

                    detail.RuleFor(d => d.Catatan)
                        .MaximumLength(500).WithMessage("Catatan maksimum 500 aksara");

                    detail.RuleFor(d => d.CatatanPengeluar)
                        .MaximumLength(500).WithMessage("Catatan Pengeluar maksimum 500 aksara");

                    detail.RuleFor(d => d.MeasurementCode)
                        .MaximumLength(50).WithMessage("Measurement Code maksimum 50 aksara");
                });
            }

            private async Task<bool> CheckStorEntitiExists(int storEntitiId, CancellationToken token)
            {
                return await _context.StorEntiti
                    .AsNoTracking()
                    .Where(x => x.StorEntitiId == storEntitiId && x.ISDELETED == false && x.IsActive == true)
                    .AnyAsync(token);
            }

            private async Task<bool> CheckStorEntitiPemohonExists(int? storEntitiId, CancellationToken token)
            {
                if (!storEntitiId.HasValue) return true;
                return await _context.StorEntiti
                    .AsNoTracking()
                    .Where(x => x.StorEntitiId == storEntitiId.Value && x.ISDELETED == false && x.IsActive == true)
                    .AnyAsync(token);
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
                    // Validate all StokEntiti exist and have sufficient stock
                    foreach (var detail in request.Details)
                    {
                        var stokEntiti = await context.StokEntiti
                            .Include(x => x.Stok)
                            .FirstOrDefaultAsync(x => x.Id == detail.StokEntitiId &&
                                                     x.ISDELETED == false &&
                                                     x.IsActive == true, cancellationToken);

                        if (stokEntiti == null)
                        {
                            return Result<Response>.ValidationFailure($"Stok Entiti dengan ID {detail.StokEntitiId} tidak wujud atau tidak aktif");
                        }

                        // Check if stock belongs to the selected issuing store
                        if (stokEntiti.StorEntitiId != request.StorEntitiId)
                        {
                            return Result<Response>.ValidationFailure($"Stok '{stokEntiti.Stok?.Nama}' bukan dari stor pengeluar yang dipilih");
                        }

                        // Check if sufficient stock is available
                        if (stokEntiti.BakiSemasa < detail.KuantitiMinta)
                        {
                            return Result<Response>.ValidationFailure($"Stok '{stokEntiti.Stok?.Nama}' tidak mencukupi. Baki semasa: {stokEntiti.BakiSemasa}, Kuantiti diminta: {detail.KuantitiMinta}");
                        }
                    }

                    // Generate reference number
                    var noRujukan = await GenerateNoRujukanAsync(cancellationToken);

                    // Create header
                    var entity = new Keluaran_KeluaranStok
                    {
                        NoRujukan = noRujukan,
                        TarikhMohon = request.TarikhMohon,
                        TarikhAmbil = request.TarikhAmbil,
                        PemohonId = request.PemohonId,
                        NamaPemohon = request.NamaPemohon,
                        Jabatan = request.Jabatan,
                        Jawatan = request.Jawatan,
                        StorEntitiPemohonId = request.StorEntitiPemohonId,
                        StorEntitiId = request.StorEntitiId,
                        PenerimaId = request.PenerimaId,
                        NamaPenerima = request.NamaPenerima,
                        TujuanCatatan = request.TujuanCatatan,
                        CatatanPengeluar = request.CatatanPengeluar,
                        StatusBungkus = request.StatusBungkus,
                        StatusId = 1, // Draf
                        IsActive = false
                    };

                    entity.SetCreated("System");
                    context.KeluaranStok.Add(entity);
                    await context.SaveChangesAsync(cancellationToken);

                    // Create details
                    foreach (var detail in request.Details)
                    {
                        var stokEntiti = await context.StokEntiti
                            .FirstOrDefaultAsync(x => x.Id == detail.StokEntitiId, cancellationToken);

                        var detailEntity = new Keluaran_KeluaranStokDetail
                        {
                            KeluaranStokId = entity.Id,
                            StokEntitiId = detail.StokEntitiId,
                            StoreId = detail.StoreId ?? request.StorEntitiId,
                            KuantitiMinta = detail.KuantitiMinta,
                            MeasurementCode = detail.MeasurementCode,
                            Catatan = detail.Catatan,
                            CatatanPengeluar = detail.CatatanPengeluar,
                            BakiSemasa = stokEntiti?.BakiSemasa,
                            Status = 1
                        };

                        detailEntity.SetCreated("System");
                        context.KeluaranStokDetail.Add(detailEntity);
                    }

                    await context.SaveChangesAsync(cancellationToken);

                    // Create approval log
                    var initialLog = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Keluaran_KeluaranStok,
                        EntityId = entity.Id,
                        ActionType = StatusTypeEnum.Draft,
                        Comments = "Permohonan Pengeluaran Stok dicipta",
                        SYSDATECREATED = DateTime.Now
                    };

                    initialLog.SetCreated("System");
                    context.ApprovalLogs.Add(initialLog);
                    await context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    // Load related entities for response
                    await context.Entry(entity)
                        .Reference(e => e.StorEntiti)
                        .LoadAsync(cancellationToken);

                    await context.Entry(entity)
                        .Collection(e => e.Details)
                        .LoadAsync(cancellationToken);

                    // Load StokEntiti for each detail
                    var detailResponses = new List<DetailResponse>();
                    foreach (var d in entity.Details)
                    {
                        await context.Entry(d)
                            .Reference(x => x.StokEntiti)
                            .LoadAsync(cancellationToken);

                        if (d.StokEntiti != null)
                        {
                            await context.Entry(d.StokEntiti)
                                .Reference(x => x.Stok)
                                .LoadAsync(cancellationToken);
                        }

                        detailResponses.Add(new DetailResponse(
                            d.Id,
                            d.StokEntitiId,
                            d.StokEntiti?.Stok?.Nama?.Substring(0, Math.Min(d.StokEntiti.Stok.Nama.Length, 20)),
                            d.StokEntiti?.Stok?.Nama,
                            d.KuantitiMinta,
                            d.KuantitiLulus,
                            d.KuantitiTerima,
                            d.BakiSemasa ?? d.StokEntiti?.BakiSemasa ?? 0,
                            d.UnitPrice,
                            d.TotalPrice,
                            d.MeasurementCode,
                            d.Catatan,
                            d.CatatanPengeluar,
                            d.Status));
                    }

                    return Result<Response>.Success(new Response(
                        entity.Id,
                        entity.NoRujukan,
                        entity.TarikhMohon,
                        entity.TarikhAmbil,
                        entity.NamaPemohon,
                        entity.Jabatan,
                        entity.Jawatan,
                        entity.StorEntitiPemohonId,
                        entity.StorEntitiId,
                        entity.StorEntiti?.Nama ?? string.Empty,
                        entity.NamaPenerima,
                        entity.TujuanCatatan,
                        entity.CatatanPengeluar,
                        entity.StatusBungkus,
                        detailResponses));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<Response>.Failure("CREATE_ERROR", $"Gagal mencipta Permohonan Pengeluaran Stok: {ex.Message}");
                }
            }

            private async Task<string> GenerateNoRujukanAsync(CancellationToken cancellationToken)
            {
                var lastRecord = await context.KeluaranStok
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                int nextNumber = 1;
                if (lastRecord != null && lastRecord.NoRujukan.StartsWith("K"))
                {
                    if (int.TryParse(lastRecord.NoRujukan.Substring(1), out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                return $"K{nextNumber:D5}";
            }
        }
    }
}