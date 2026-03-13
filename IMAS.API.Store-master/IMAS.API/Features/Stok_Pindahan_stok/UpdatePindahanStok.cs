using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_stok
{
    public static class UpdatePindahanStok
    {
        public record Command(
            int Id,
            DateTime TarikhMohon,
            int? PegMohonId,
            int? StoreIdPemohon,
            int? StoreIdPengeluar,
            string? Catatan,
            string? CatatanPengeluar,
            List<DetailCommand> Details
        ) : IRequest<Result<Response>>;

        public record DetailCommand(
            int? Id,
            int StokEntitiId,
            int StoreId,
            decimal KuantitiMohon,
            decimal UnitPrice,
            string? MeasurementCode,
            string? Catatan,
            bool IsDeleted = false
        );

        public record Response(int Id, string Refno);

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

            public static Result<T> Failure(string code, string message) => new()
            {
                IsSuccess = false,
                Error = new
                {
                    code,
                    error = message
                }
            };
        }

        // =============================
        // VALIDATOR
        // =============================
        public class Validator : AbstractValidator<Command>
        {
            private readonly MyStoreDbContext _context;

            public Validator(MyStoreDbContext context)
            {
                _context = context;

                RuleFor(x => x.PegMohonId)
                     .GreaterThan(0).WithMessage("PegMohonId diperlukan");

                RuleFor(x => x.StoreIdPemohon)
                    .GreaterThan(0).WithMessage("StoreIdPemohon diperlukan");

                RuleFor(x => x.Catatan)
                     .MaximumLength(500).WithMessage("Catatan maksimum 500 aksara");

                RuleFor(x => x.CatatanPengeluar)
                     .MaximumLength(1000).WithMessage("Catatan Pengeluar maksimum 1000 aksara");

                RuleFor(x => x.Details)
                     .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");

                RuleFor(x => x.TarikhMohon)
                    .NotEmpty().WithMessage("Tarikh Mohon diperlukan");



                RuleForEach(x => x.Details).ChildRules(detail =>
                {

                    detail.RuleFor(d => d.StokEntitiId)
                        .GreaterThan(0).WithMessage("Stok Entiti diperlukan");

                    detail.RuleFor(d => d.StoreId)
                        .GreaterThan(0).WithMessage("Store Id diperlukan");

                    detail.RuleFor(d => d.KuantitiMohon)
                        .GreaterThan(0).WithMessage("Kuantiti minta mesti lebih daripada 0");

                    detail.RuleFor(d => d.UnitPrice)
                        .NotNull().WithMessage("Harga unit diperlukan")
                        .GreaterThan(0).WithMessage("Harga unit mesti lebih daripada 0");

                    detail.RuleFor(d => d.Catatan)
                        .MaximumLength(500).WithMessage("Catatan maksimum 500 aksara");

                    detail.RuleFor(d => d.MeasurementCode)
                        .MaximumLength(50).WithMessage("Measurement Code maksimum 50 aksara");

                });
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
                    var entity = await context.PindahanStok
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                    if (entity == null)
                    {
                        return Result<Response>.Failure("NOT_FOUND", "Pindahan Stok tidak dijumpai");
                    }

                    // UPDATE HEADER
                    entity.PegMohonId = request.PegMohonId;
                    entity.StoreIdPemohon = request.StoreIdPemohon;
                    entity.StoreIdPengeluar = request.StoreIdPengeluar;
                    entity.Catatan = request.Catatan;
                    entity.CatatanPengeluar = request.CatatanPengeluar;
                    entity.TarikhMohon = request.TarikhMohon;
                    entity.SetModified("System");

                    // ==========================
                    // UPDATE DETAILS
                    // ==========================
                    var detailDict = entity.Details.ToDictionary(x => x.Id);

                    foreach (var detail in request.Details)
                    {
                        if (detail.Id.HasValue && detailDict.TryGetValue(detail.Id.Value, out var existingDetail))
                        {
                            if (detail.IsDeleted)
                            {
                                existingDetail.SetDeleted();
                            }
                            else
                            {
                                existingDetail.StokEntitiId = detail.StokEntitiId;
                                existingDetail.StoreId = detail.StoreId;
                                existingDetail.KuantitiMohon = detail.KuantitiMohon;
                                existingDetail.UnitPrice = detail.UnitPrice;
                                existingDetail.TotalPrice = detail.KuantitiMohon * detail.UnitPrice;
                                existingDetail.MeasurementCode = detail.MeasurementCode;
                                existingDetail.Catatan = detail.Catatan;
                                existingDetail.SetModified("System");
                            }
                        }
                        else if (!detail.IsDeleted)
                        {
                            var newDetail = new Stok_PindahanStokDetail
                            {
                                PindahanStok = entity,
                                StokEntitiId = detail.StokEntitiId,
                                StoreId = detail.StoreId,
                                KuantitiMohon = detail.KuantitiMohon,
                                UnitPrice = detail.UnitPrice,
                                TotalPrice = detail.KuantitiMohon * detail.UnitPrice,
                                MeasurementCode = detail.MeasurementCode,
                                Catatan = detail.Catatan
                            };
                            newDetail.SetCreated("System");

                            context.PindahanStokDetail.Add(newDetail);
                        }
                    }

                    await context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    return Result<Response>.Success(new Response(entity.Id, entity.Refno));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return Result<Response>.Failure(
                        "UPDATE_ERROR",
                        $"Gagal mengemaskini Pindahan Stok: {ex.Message}"
                    );
                }
            }
        }
    }
}