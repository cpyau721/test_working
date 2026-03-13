using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.definisi_lokasi_seksyen
{
    public static class CreateLokasiSeksyen
    {
        public record Command(string Kod, string Keterangan) : IRequest<Result<Response>>;
        public record Response(int Id, string Kod, string Keterangan);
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
            private readonly MyStoreDbContext _context;
            public Validator(MyStoreDbContext context)
            {
                _context = context;

                RuleFor(x => x.Kod)
                    .NotEmpty().WithMessage("Kod diperlukan")
                    .Length(1, 20).WithMessage("Kod mesti antara 1 hingga 20 aksara")
                    .MustAsync(CheckUniqueKod).WithMessage($"Kod sudah wujud dalam sistem");

                RuleFor(x => x.Keterangan)
                    .NotEmpty().WithMessage("Keterangan diperlukan")
                    .MaximumLength(200).WithMessage("Keterangan maksimum 200 aksara");
            }

            private async Task<bool> CheckUniqueKod(string kod, CancellationToken token)
            {
                if (string.IsNullOrEmpty(kod))
                    return false;

                var existingRecord = await _context.LokasiSeksyen
                    .AsNoTracking()
                    .Where(x => x.Kod.ToLower() == kod.ToLower())
                    .FirstOrDefaultAsync(token);

                // Return true if kod is unique (no existing record found)
                return existingRecord == null;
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

                var entity = new Definisi_LokasiSeksyen
                {
                    Kod = request.Kod,
                    Keterangan = request.Keterangan,
                    StatusId = 1,
                    IsActive = false
                };

                entity.SetCreated("StoreUser");
                context.LokasiSeksyen.Add(entity);
                await context.SaveChangesAsync(cancellationToken);

                var initialLog = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Definisi_LokasiSeksyen,
                    EntityId = entity.Id,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Rekod dicipta",
                    SYSDATECREATED = DateTime.Now
                };

                initialLog.SetCreated("StoreUser");
                context.ApprovalLogs.Add(initialLog);
                await context.SaveChangesAsync(cancellationToken);

                var response = new Response(entity.Id, entity.Kod, entity.Keterangan);
                return Result<Response>.Success(response);
            }
        }
    }
}