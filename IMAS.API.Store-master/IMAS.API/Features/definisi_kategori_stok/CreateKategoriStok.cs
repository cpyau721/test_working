using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.definisi_kategori_stok
{
    public static class CreateKategoriStok
    {
        public record Command(int klasifikasiStokId, string kodSub, string keterangan) : IRequest<Result<Response>>;
        public record Response(int Id, int klasifikasiStokId, string? klasifikasiStokKod, string kodSub, string keterangan);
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

            // For validation errors
            public static Result<T> ValidationFailure(string errorMessage) => new()
            {
                IsSuccess = false,
                Error = new { error = errorMessage }
            };

            // For other types of errors (optional)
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
            private readonly MyStoreDbContext _db;
            public Validator(MyStoreDbContext db)
            {
                _db = db ?? throw new ArgumentNullException(nameof(db));

                RuleFor(x => x.klasifikasiStokId)
                    .NotEmpty().WithMessage("Klasifikasi Stok Id is required");

                RuleFor(x => x.kodSub)
                    .NotEmpty().WithMessage("Kod is required")
                    .Length(2, 100).WithMessage("Kod must be between 2 and 100 characters")
                    .Must(x => !string.IsNullOrWhiteSpace(x)).WithMessage("Kod is required");

                RuleFor(x => x.keterangan)
                    .NotEmpty().WithMessage("Keterangan is required");

                // Composite uniqueness rule (async)
                RuleFor(x => x)
                    .MustAsync(BeUniqueKlasifikasiKodSub)
                    .WithMessage("Rekod gabungan klasifikasi dan kod sub sudah wujud");
            }

            private async Task<bool> BeUniqueKlasifikasiKodSub(Command cmd, CancellationToken ct)
            {
                var kod = cmd.kodSub?.Trim();
                if (string.IsNullOrEmpty(kod))
                    return true; // Let NotEmpty/Length rules handle empties

                // Normalize if needed depending on collation (e.g. .ToUpperInvariant())
                return !await _db.KategoriStok
                    .AnyAsync(e => e.KlasifikasiStokId == cmd.klasifikasiStokId && e.KodSub == kod, ct);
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

                var kodSubNormalized = request.kodSub?.Trim();
                var entity = new Definisi_KategoriStok
                {
                    KlasifikasiStokId = request.klasifikasiStokId,
                    KodSub = kodSubNormalized!,
                    Keterangan = request.keterangan,
                    StatusId = 1,
                };
                entity.SetCreated("StoreUser");
                context.KategoriStok.Add(entity);
                await context.SaveChangesAsync(cancellationToken);
                await context.Entry(entity).Reference(e => e.KlasifikasiStok).LoadAsync(cancellationToken);


                var initialLog = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Definisi_KategoriStok,
                    EntityId = entity.KlasifikasiStokId,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Rekod dicipta",
                    SYSDATECREATED = DateTime.Now
                };
                initialLog.SetCreated("StoreUser");
                context.ApprovalLogs.Add(initialLog);
                await context.SaveChangesAsync(cancellationToken);

                var response = new Response(entity.Id,
                    entity.KlasifikasiStokId,
                    entity.KlasifikasiStok?.Kod,
                    entity.KodSub,
                    entity.Keterangan);
                return Result<Response>.Success(response);
            }
        }

    }

}
