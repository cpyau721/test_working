using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS.API.Shared.Services;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.definisi_stok
{
    public class CreateStok
    {
        //public record Command(
        //    int KategoriStokId,
        //    string KodStok,
        //    string Nama,
        //    string Keterangan,
        //    string Jenama,
        //    string Model) : IRequest<Result<Response>>;

        //public record Response(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string Jenama, string Model);
        public record Command(int KategoriStokId, string KodStok, string Nama, string Keterangan, string? ImageFilename, string? ImageUrl) : IRequest<Result<Response>>;
         
        public record Response(int Id, int KategoriStokId, string KodStok, string Nama, string Keterangan, string? ImageUrl);

        public record Result<T>
        {
            public bool IsSuccess { get; private set; }
            public T? Value { get; private set; }
            public object? Error { get; private set; }

            private Result() { }

            public static Result<T> Success(T value) => new()
            {
                IsSuccess = true, Value = value
            };

            public static Result<T> ValidationFailure(string errorMessage) => new()
            {
                IsSuccess = false, Error = new { error = errorMessage }
            };

            public static Result<T> Failure(string errorCode, string errorMessage) => new()
            {
                IsSuccess = false,
                Error = new
                {
                    code = errorCode, error = errorMessage
                }
            };
        }

        public class Validator : AbstractValidator<Command>
        {
            private readonly MyStoreDbContext _context;
            public Validator(MyStoreDbContext context)
            {
                _context = context;

                //RuleFor(x => x.KategoriStokId)
                //    .GreaterThan(0).WithMessage("Kategori Stok diperlukan")
                //    .MustAsync(CheckKategoriStokExists).WithMessage("Kategori Stok tidak wujud");

                RuleFor(x => x.KodStok)
                    .NotEmpty().WithMessage("Kod Stok diperlukan")
                    .MaximumLength(50).WithMessage("Kod Stok maksimum 50 aksara")
                    .MustAsync(CheckKodStokUnique).WithMessage("Kod Stok sudah wujud");

                RuleFor(x => x.Nama)
                    //.NotEmpty().WithMessage("Nama diperlukan")
                    .MaximumLength(200).WithMessage("Nama maksimum 200 aksara");

                RuleFor(x => x.Keterangan)
                    .MaximumLength(500).WithMessage("Keterangan maksimum 500 aksara");
            }

            //private async Task<bool> CheckKategoriStokExists(int kategoriStokId, CancellationToken token)
            //{
            //    return await _context.KategoriStok
            //        .AsNoTracking()
            //        .Where(x => x.Id == kategoriStokId && x.ISDELETED == false)
            //        .AnyAsync(token);
            //}

            private async Task<bool> CheckKodStokUnique(string kodStok, CancellationToken token)
            {
                return !await _context.Stok
                    .AsNoTracking()
                    .Where(x => x.KodStok == kodStok && x.ISDELETED == false)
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

                var entity = new Definisi_Stok
                {
                    KategoriStokId = request.KategoriStokId,
                    KodStok = request.KodStok,
                    Nama = request.Nama,
                    Keterangan = request.Keterangan,
                    ImageFilename = request.ImageFilename,
                    ImageUrl = request.ImageUrl,
                    StatusId = (int)StatusTypeEnum.Draft,
                    IsActive = false
                };

                entity.SetCreated("StoreUser");
                context.Stok.Add(entity);
                //await context.SaveChangesAsync(cancellationToken);

                var initialLog = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Definisi_Stok,
                    EntityId = entity.Id,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Rekod Stok dicipta",
                    SYSDATECREATED = DateTime.Now
                };
                initialLog.SetCreated("StoreUser");
                context.ApprovalLogs.Add(initialLog);

                await context.SaveChangesAsync(cancellationToken);

                var response = new Response(entity.Id, entity.KategoriStokId, entity.KodStok, entity.Nama, entity.Keterangan, entity.ImageUrl);
                //var response = new Response(entity.Id, entity.KategoriStokId, entity.Nama, entity.Keterangan, entity.ImageUrl);
                return Result<Response>.Success(response);
            }
        }
    }
}
