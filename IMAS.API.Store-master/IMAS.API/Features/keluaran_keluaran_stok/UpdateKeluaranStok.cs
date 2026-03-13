using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.keluaran.keluaran_stok
{
    public static class UpdateKeluaranStok
    {
        public record Command(
            int Id,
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
            DateTime? TarikhTerima,
            string? TujuanCatatan,
            string? CatatanPengeluar,
            string? VerifyBy,
            DateTime? VerifyDate,
            DateTime? ApproveDate,
            bool? StatusBungkus,
            int? JenisKelulusan,
            string? Komen,
            List<DetailCommand> Details) : IRequest<Result<Response>>;

        public record DetailCommand(
            int? Id, // null for new items
            int StokEntitiId,
            int? StoreId,
            decimal KuantitiMinta,
            decimal? KuantitiLulus,
            decimal? KuantitiTerima,
            decimal? UnitPrice,
            decimal? TotalPrice,
            string? MeasurementCode,
            string? Catatan,
            string? CatatanPengeluar,
            int? Status,
            bool IsDeleted = false);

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
            DateTime? TarikhTerima,
            string? TujuanCatatan,
            string? CatatanPengeluar,
            string? VerifyBy,
            DateTime? VerifyDate,
            DateTime? ApproveDate,
            bool? StatusBungkus,
            int StatusId,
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

                RuleFor(x => x.Id)
                    .GreaterThan(0).WithMessage("ID diperlukan");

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

                RuleFor(x => x.NamaPenerima)
                    .MaximumLength(200).WithMessage("Nama Penerima maksimum 200 aksara");

                RuleFor(x => x.VerifyBy)
                    .MaximumLength(200).WithMessage("VerifyBy maksimum 200 aksara");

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
                    var entity = await context.KeluaranStok
                        .Include(x => x.Details)
                        .Include(x => x.StorEntiti)
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                    if (entity == null)
                    {
                        return Result<Response>.Failure("NOT_FOUND", "Permohonan Pengeluaran Stok tidak dijumpai");
                    }

                    // Validate all StokEntiti exist and have sufficient stock (for non-deleted details)
                    foreach (var detail in request.Details.Where(d => !d.IsDeleted))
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

                        if (stokEntiti.StorEntitiId != request.StorEntitiId)
                        {
                            return Result<Response>.ValidationFailure($"Stok '{stokEntiti.Stok?.Nama}' bukan dari stor pengeluar yang dipilih");
                        }

                        // Check stock sufficiency only for newly added qty
                        var existingDetail = entity.Details.FirstOrDefault(d => d.Id == detail.Id);
                        var previousQty = existingDetail?.KuantitiMinta ?? 0;
                        var additionalQty = detail.KuantitiMinta - previousQty;

                        if (additionalQty > 0 && stokEntiti.BakiSemasa < additionalQty)
                        {
                            return Result<Response>.ValidationFailure($"Stok '{stokEntiti.Stok?.Nama}' tidak mencukupi. Baki semasa: {stokEntiti.BakiSemasa}");
                        }
                    }

                    // Update header
                    entity.TarikhMohon = request.TarikhMohon;
                    entity.TarikhAmbil = request.TarikhAmbil;
                    entity.PemohonId = request.PemohonId;
                    entity.NamaPemohon = request.NamaPemohon;
                    entity.Jabatan = request.Jabatan;
                    entity.Jawatan = request.Jawatan;
                    entity.StorEntitiPemohonId = request.StorEntitiPemohonId;
                    entity.StorEntitiId = request.StorEntitiId;
                    entity.PenerimaId = request.PenerimaId;
                    entity.NamaPenerima = request.NamaPenerima;
                    entity.TarikhTerima = request.TarikhTerima;
                    entity.TujuanCatatan = request.TujuanCatatan;
                    entity.CatatanPengeluar = request.CatatanPengeluar;
                    entity.VerifyBy = request.VerifyBy;
                    entity.StatusBungkus = request.StatusBungkus;


                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.JenisKelulusan);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;

                    entity.SetModified("System");

                    // Update details
                    foreach (var detail in request.Details)
                    {
                        if (detail.Id.HasValue && detail.Id > 0)
                        {
                            var existingDetail = entity.Details.FirstOrDefault(d => d.Id == detail.Id);
                            if (existingDetail != null)
                            {
                                if (detail.IsDeleted)
                                {
                                    existingDetail.SetDeleted();
                                }
                                else
                                {
                                    existingDetail.StokEntitiId = detail.StokEntitiId;
                                    existingDetail.StoreId = detail.StoreId ?? request.StorEntitiId;
                                    existingDetail.KuantitiMinta = detail.KuantitiMinta;
                                    existingDetail.KuantitiLulus = detail.KuantitiLulus;
                                    existingDetail.KuantitiTerima = detail.KuantitiTerima;
                                    existingDetail.UnitPrice = detail.UnitPrice;
                                    existingDetail.TotalPrice = detail.TotalPrice;
                                    existingDetail.MeasurementCode = detail.MeasurementCode;
                                    existingDetail.Catatan = detail.Catatan;
                                    existingDetail.CatatanPengeluar = detail.CatatanPengeluar;
                                    existingDetail.Status = detail.Status;
                                }
                                existingDetail.SetModified("System");
                            }
                        }
                        else if (!detail.IsDeleted)
                        {
                            var stokEntiti = await context.StokEntiti
                                .FirstOrDefaultAsync(x => x.Id == detail.StokEntitiId, cancellationToken);

                            var newDetail = new Keluaran_KeluaranStokDetail
                            {
                                KeluaranStokId = entity.Id,
                                StokEntitiId = detail.StokEntitiId,
                                StoreId = detail.StoreId ?? request.StorEntitiId,
                                KuantitiMinta = detail.KuantitiMinta,
                                KuantitiLulus = detail.KuantitiLulus,
                                KuantitiTerima = detail.KuantitiTerima,
                                UnitPrice = detail.UnitPrice,
                                TotalPrice = detail.TotalPrice,
                                MeasurementCode = detail.MeasurementCode,
                                Catatan = detail.Catatan,
                                CatatanPengeluar = detail.CatatanPengeluar,
                                BakiSemasa = stokEntiti?.BakiSemasa,
                                Status = detail.Status ?? 1
                            };

                            newDetail.SetCreated("System");
                            context.KeluaranStokDetail.Add(newDetail);
                        }
                    }

                    // Add approval log
                    var log = new ApprovalLog
                    {
                        EntityTypeId = (int)EntityTypeEnum.Keluaran_KeluaranStok,
                        EntityId = entity.Id,
                        ActionType = actionType,
                        Comments = request.Komen,
                        SYSDATECREATED = DateTime.Now,
                        SYSUSERCREATED = "System"
                    };
                    context.ApprovalLogs.Add(log);

                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    // Reload entity with all related data
                    await context.Entry(entity).ReloadAsync(cancellationToken);
                    await context.Entry(entity)
                        .Collection(e => e.Details)
                        .Query()
                        .Where(d => d.ISDELETED == false)
                        .Include(d => d.StokEntiti)
                            .ThenInclude(s => s!.Stok)
                        .LoadAsync(cancellationToken);

                    var detailResponses = entity.Details
                        .Where(d => d.ISDELETED == false)
                        .Select(d => new DetailResponse(
                            d.Id,
                            d.StokEntitiId,
                            d.StokEntiti?.Stok?.Nama?.Substring(0, Math.Min(d.StokEntiti.Stok.Nama?.Length ?? 0, 20)),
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
                            d.Status
                        )).ToList();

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
                        entity.TarikhTerima,
                        entity.TujuanCatatan,
                        entity.CatatanPengeluar,
                        entity.VerifyBy,
                        entity.VerifyDate,
                        entity.ApproveDate,
                        entity.StatusBungkus,
                        entity.StatusId,
                        detailResponses));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return Result<Response>.Failure("UPDATE_ERROR", $"Gagal mengemaskini Permohonan Pengeluaran Stok: {ex.Message}");
                }
            }

            /// <summary>
            /// Process stock issuance - deduct quantities from stock when approved.
            /// Uses KuantitiLulus if set, otherwise falls back to KuantitiMinta.
            /// Also snapshots BakiSemasa after deduction on each detail line.
            /// </summary>
            private async Task ProcessStockIssuanceAsync(
                Keluaran_KeluaranStok entity,
                List<DetailCommand> details,
                CancellationToken cancellationToken)
            {
                foreach (var detail in details.Where(d => !d.IsDeleted))
                {
                    var stokEntiti = await context.StokEntiti
                        .FirstOrDefaultAsync(x => x.Id == detail.StokEntitiId, cancellationToken);

                    if (stokEntiti != null)
                    {
                        var quantityToDeduct = detail.KuantitiLulus ?? detail.KuantitiMinta;
                        stokEntiti.JumlahKeluaran += quantityToDeduct;
                        stokEntiti.SetModified("System");

                        // Snapshot the post-deduction balance on the detail line
                        var detailEntity = entity.Details.FirstOrDefault(d => d.StokEntitiId == detail.StokEntitiId);
                        if (detailEntity != null)
                        {
                            detailEntity.BakiSemasa = stokEntiti.BakiSemasa - quantityToDeduct;
                        }
                    }
                }
            }
        }
    }
}