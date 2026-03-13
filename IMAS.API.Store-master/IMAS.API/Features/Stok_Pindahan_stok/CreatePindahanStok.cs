using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_stok
{
    public static class CreatePindahanStok
    {
        // =============================
        // COMMAND
        // =============================
        public record Command(
            DateTime TarikhMohon,
            int? PegMohonId,
            int? StoreIdPemohon,
            int? StoreIdPengeluar,
            string? Catatan,
            string? CatatanPengeluar,
            List<DetailCommand> Details
        ) : IRequest<Result<Response>>;


        public record DetailCommand(
            int StokEntitiId,
            int StoreId,
            decimal KuantitiMohon,
            decimal UnitPrice,
            string? MeasurementCode,
            string? Catatan

        );

        public record Response(int Id, string Refno);


        // =============================
        // RESULT
        // =============================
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
                    .GreaterThan(0).WithMessage("storeIdPemohon diperlukan");

                RuleFor(x => x.Catatan)
                     .MaximumLength(500).WithMessage("Catatan maksimum 500 aksara");

                RuleFor(x => x.CatatanPengeluar)
                     .MaximumLength(1000).WithMessage("Catatan Pengeluar maksimum 1000 aksara");

                RuleFor(x => x.TarikhMohon)
                    .NotEmpty().WithMessage("Tarikh Mohon diperlukan");

                RuleFor(x => x.Details)
                    .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");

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


        // =============================
        // HANDLER
        // =============================
        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Result<Response>>
        {

            private readonly IValidator<Command> validator = new Validator(context);

            public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
            {

                /**/
                var validationResult = await validator.ValidateAsync(request, cancellationToken);
                if (!validationResult.IsValid)
                {
                    return Result<Response>.ValidationFailure(validationResult.ToString());
                }
                
                // Generate reference number
                var noRujukan = await GenerateNoRujukanAsync(context,cancellationToken);

                // =====================================
                // CREATE PindahanStok
                // =====================================
                var entity = new Stok_PindahanStok
                {
                    Refno = noRujukan,
                    TarikhMohon = request.TarikhMohon,
                    PegMohonId = request.PegMohonId,
                    StoreIdPemohon = request.StoreIdPemohon,
                    StoreIdPengeluar = request.StoreIdPengeluar,
                    Catatan = request.Catatan,
                    CatatanPengeluar = request.CatatanPengeluar,
                    StatusId = 1,
                    IsActive=true
                };


                foreach (var d in request.Details)
                {
                    entity?.Details?.Add(new Stok_PindahanStokDetail
                    {
                        PindahanStok = entity,
                        Refno = noRujukan,
                        StoreId = d.StoreId,
                        StokEntitiId = d.StokEntitiId,
                        KuantitiMohon = d.KuantitiMohon,
                        UnitPrice = d.UnitPrice,
                        TotalPrice = d.KuantitiMohon * d.UnitPrice,
                        Catatan = d.Catatan,
                        Status = 1,
                        MeasurementCode = d.MeasurementCode
                    });
                }


                entity?.SetCreated("StoreUser");
                context.Add(entity);
                await context.SaveChangesAsync(cancellationToken);


              


                // =====================================
                // CREATE APPROVAL LOG
                // =====================================
                var log = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Stok_PindahanStok,
                    EntityId = entity?.Id ?? 0,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Permohonan Pengeluaran Stok antara Stor dicipta",
                    SYSDATECREATED = DateTime.Now
                };

                log.SetCreated("System");
                context.ApprovalLogs.Add(log);


                await context.SaveChangesAsync(cancellationToken);


                return Result<Response>.Success(new Response(entity.Id, entity.Refno));
            }

            private static async Task<string> GenerateNoRujukanAsync(MyStoreDbContext context,CancellationToken cancellationToken)
            {
                var lastRecord = await context.PindahanStok
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                int nextNumber = 1;
                if (lastRecord != null && lastRecord.Refno.StartsWith("P"))
                {
                    if (int.TryParse(lastRecord.Refno.Substring(1), out int lastNumber))
                    {
                        nextNumber = lastNumber + 1;
                    }
                }

                return $"P{nextNumber:D5}";
            }

        }
    }
}