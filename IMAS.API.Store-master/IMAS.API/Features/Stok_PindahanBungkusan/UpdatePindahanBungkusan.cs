using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_bungkusan
{
    public static class UpdatePindahanBungkusan
    {
        public record Command(
            int Id,
            DateTime TarikhMohon,
            int? PegMohonId,
            string StorMohon,
            string StorPengeluar,
            string? Catatan,
            List<DetailCommand> Details
        ) : IRequest<Result<Response>>;

        public record DetailCommand(
            int? Id,
            int StoreId,
            decimal? KuantitiDiBungkus,
            string? MaklumatPembungkusan,
            string? MaklumatPenghantaran,
            string? Catatan,
            bool IsDeleted = false
        );

        public record Response(
            int Id,
            string Refno,
            DateTime TarikhMohon,
            List<DetailResponse> Details
        );

        public record DetailResponse(
            int Id,
            string? Refno,
            int PindahanBungkusanId,
            int StoreId,
            decimal? KuantitiDiBungkus,
            string? MaklumatPembungkusan,
            string? MaklumatPenghantaran,
            string? Catatan,
            int Status
        );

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

        public class Validator : AbstractValidator<Command>
        {
            private readonly MyStoreDbContext _context;

            public Validator(MyStoreDbContext context)
            {
                _context = context;

                RuleFor(x => x.StorMohon)
                    .NotEmpty().WithMessage("Stor Mohon diperlukan");

                RuleFor(x => x.StorPengeluar)
                    .NotEmpty().WithMessage("Stor Pengeluar diperlukan");

                RuleFor(x => x.Details)
                    .NotEmpty().WithMessage("Sekurang-kurangnya satu item diperlukan");

                RuleFor(x => x.Catatan)
                    .MaximumLength(255).WithMessage("Catatan maksimum 255 aksara");

                RuleForEach(x => x.Details).ChildRules(detail =>
                {
                    detail.RuleFor(d => d.StoreId)
                        .GreaterThan(0).WithMessage("StoreId diperlukan");

                    detail.RuleFor(d => d.KuantitiDiBungkus)
                        .GreaterThan(0).When(d => d.KuantitiDiBungkus.HasValue)
                        .WithMessage("Kuantiti mesti lebih daripada 0");

                    detail.RuleFor(d => d.MaklumatPembungkusan)
                        .MaximumLength(500);

                    detail.RuleFor(d => d.MaklumatPenghantaran)
                        .MaximumLength(500);

                    detail.RuleFor(d => d.Catatan)
                        .MaximumLength(500);
                });
            }
        }

        public class Handler(MyStoreDbContext context)
            : IRequestHandler<Command, Result<Response>>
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
                    var entity = await context.PindahanBungkusan
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                    if (entity == null)
                    {
                        return Result<Response>.Failure("NOT_FOUND", "Pindahan Bungkusan tidak dijumpai");
                    }

                    // Update Header
                    entity.TarikhMohon = request.TarikhMohon;
                    entity.PegMohonId = request.PegMohonId;
                    entity.StorMohon = request.StorMohon;
                    entity.StorPengeluar = request.StorPengeluar;
                    entity.Catatan = request.Catatan;

                    entity.SetModified("System");

                    // Update Details
                    foreach (var detail in request.Details)
                    {
                        if (detail.Id.HasValue && detail.Id > 0)
                        {
                            var existingDetail = entity.Details.FirstOrDefault(x => x.Id == detail.Id);

                            if (existingDetail != null)
                            {
                                if (detail.IsDeleted)
                                {
                                    existingDetail.SetDeleted();
                                }
                                else
                                {
                                    existingDetail.StoreId = detail.StoreId;
                                    existingDetail.KuantitiDiBungkus = detail.KuantitiDiBungkus;
                                    existingDetail.MaklumatPembungkusan = detail.MaklumatPembungkusan;
                                    existingDetail.MaklumatPenghantaran = detail.MaklumatPenghantaran;
                                    existingDetail.Catatan = detail.Catatan;

                                    existingDetail.SetModified("System");
                                }
                            }
                        }
                        else if (!detail.IsDeleted)
                        {
                            var newDetail = new Stok_PindahanBungkusanDetail
                            {
                                PindahanBungkusan = entity,
                                PindahanBungkusanId = entity.Id,
                                StoreId = detail.StoreId,
                                KuantitiDiBungkus = detail.KuantitiDiBungkus,
                                MaklumatPembungkusan = detail.MaklumatPembungkusan,
                                MaklumatPenghantaran = detail.MaklumatPenghantaran,
                                Catatan = detail.Catatan,
                                Status = 1
                            };

                            newDetail.SetCreated("System");

                            context.PindahanBungkusanDetail.Add(newDetail);
                        }
                    }

                    await context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    await context.Entry(entity)
                        .Collection(e => e.Details)
                        .Query()
                        .Where(d => d.ISDELETED == false)
                        .LoadAsync(cancellationToken);

                    var detailResponses = entity.Details
                        .Where(d => d.ISDELETED == false)
                        .Select(d => new DetailResponse(
                            d.Id,
                            d.Refno,
                            d.PindahanBungkusanId,
                            d.StoreId,
                            d.KuantitiDiBungkus,
                            d.MaklumatPembungkusan,
                            d.MaklumatPenghantaran,
                            d.Catatan,
                            d.Status
                        )).ToList();

                    return Result<Response>.Success(new Response(
                        entity.Id,
                        entity.Refno,
                        entity.TarikhMohon,
                        detailResponses
                    ));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return Result<Response>.Failure(
                        "UPDATE_ERROR",
                        $"Gagal mengemaskini Pindahan Bungkusan: {ex.Message}"
                    );
                }
            }
        }
    }
}