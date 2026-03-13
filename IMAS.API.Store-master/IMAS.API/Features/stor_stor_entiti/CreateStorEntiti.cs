using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS_API_Example.Features.stor.stor_entiti
{
    public static class CreateStorEntiti
    {
        public record Command(
            int KategoriStorId,
            string Kod,
            string Nama,
            string? Lokasi,
            string? Address1,
            string? Address2,
            string? Address3,
            string? Bandar,
            string? Poskod,
            string? Negeri) : IRequest<Result<Response>>;

        public record Response(int Id, int KategoriStorId, string KategoriStorKod, string Kod, string Nama);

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

                RuleFor(x => x.KategoriStorId)
                    .GreaterThan(0).WithMessage("Kategori Stor diperlukan")
                    .MustAsync(CheckKategoriStorExists).WithMessage("Kategori Stor tidak wujud");

                RuleFor(x => x.Kod)
                    .NotEmpty().WithMessage("Kod diperlukan")
                    .Length(1, 20).WithMessage("Kod mesti antara 1 hingga 20 aksara")
                    .MustAsync(CheckUniqueKod).WithMessage($"Kod sudah wujud dalam sistem");

                RuleFor(x => x.Nama)
                    .NotEmpty().WithMessage("Nama diperlukan")
                    .MaximumLength(200).WithMessage("Nama maksimum 200 aksara");

                RuleFor(x => x.Lokasi).MaximumLength(500).WithMessage("Lokasi maksimum 500 aksara");
                RuleFor(x => x.Address1).MaximumLength(200).WithMessage("Alamat 1 maksimum 200 aksara");
                RuleFor(x => x.Address2).MaximumLength(200).WithMessage("Alamat 2 maksimum 200 aksara");
                RuleFor(x => x.Address3).MaximumLength(200).WithMessage("Alamat 3 maksimum 200 aksara");
                RuleFor(x => x.Bandar).MaximumLength(100).WithMessage("Bandar maksimum 100 aksara");
                RuleFor(x => x.Poskod).MaximumLength(10).WithMessage("Poskod maksimum 10 aksara");
                RuleFor(x => x.Negeri).MaximumLength(50).WithMessage("Negeri maksimum 50 aksara");
            }

            private async Task<bool> CheckKategoriStorExists(int kategoriStorId, CancellationToken token)
            {
                var kategoriStor = await _context.KategoriStor
                    .AsNoTracking()
                    .Where(x => x.Id == kategoriStorId && x.ISDELETED == false)
                    .FirstOrDefaultAsync(token);

                return kategoriStor != null;
            }

            private async Task<bool> CheckUniqueKod(string kod, CancellationToken token)
            {
                if (string.IsNullOrEmpty(kod))
                    return false;

                var existingRecord = await _context.StorEntiti
                    .AsNoTracking()
                    .Where(x => x.Kod.ToLower() == kod.ToLower())
                    .FirstOrDefaultAsync(token);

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

                var entity = new Stor_StorEntiti
                {
                    KategoriStorId = request.KategoriStorId,
                    Kod = request.Kod,
                    Nama = request.Nama,
                    Lokasi = request.Lokasi,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    Address3 = request.Address3,
                    Bandar = request.Bandar,
                    Poskod = request.Poskod,
                    Negeri = request.Negeri,
                    StatusId = 1,
                    IsActive = false
                };

                entity.SetCreated("StoreUser");
                context.StorEntiti.Add(entity);
                await context.SaveChangesAsync(cancellationToken);

                // Load KategoriStor for response
                await context.Entry(entity)
                    .Reference(e => e.KategoriStor)
                    .LoadAsync(cancellationToken);

                var initialLog = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Stor_StorEntiti,
                    EntityId = entity.StorEntitiId,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Rekod Stor Entiti dicipta",
                    SYSDATECREATED = DateTime.Now
                };

                initialLog.SetCreated("StoreUser");
                context.ApprovalLogs.Add(initialLog);
                await context.SaveChangesAsync(cancellationToken);

                var response = new Response(
                    entity.StorEntitiId,
                    entity.KategoriStorId,
                    entity.KategoriStor?.Kod ?? string.Empty,
                    entity.Kod,
                    entity.Nama);

                return Result<Response>.Success(response);
            }
        }
    }
}