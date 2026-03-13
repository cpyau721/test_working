using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;

namespace IMAS.API.Features.stok_terimaan_stok
{
    public class CreateTerimaanStok
    {
        public record Command(
            string NoRujukan,
            string NamaKakitangan,
            int JenisTerimaanId,
            string NamaPembekal,
            DateTime? TarikhLO,
            string NoLO,
            DateTime? TarikhDO,
            string NoDO,
            DateTime TarikhTerima,
            string? MaklumatPengangkutan,
            string? Catatan,
            List<DetailCommand> Details) : IRequest<Result<Response>>;

        public record DetailCommand(int StokEntitiId, decimal Kuantiti, decimal HargaPerUnit);
        public record Response(int Id, string NoRujukan);
        public record Result<T>
        {
            public bool IsSuccess { get; private set; }
            public T? Value { get; private set; }
            public object? Error { get; private set; }
            private Result() { }
            public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };
            public static Result<T> ValidationFailure(string errorMessage) => new() { IsSuccess = false, Error = new { error = errorMessage } };
        }

        public class Validator : AbstractValidator<Command>
        {
            private readonly MyStoreDbContext _context;
            public Validator(MyStoreDbContext context)
            {
                RuleFor(x => x.NoRujukan).NotEmpty().MaximumLength(50);
                RuleFor(x => x.NamaKakitangan).NotEmpty().MaximumLength(200);
                RuleFor(x => x.NoLO).NotEmpty();
                RuleFor(x => x.NoDO).NotEmpty();
                RuleFor(x => x.Details).NotEmpty().WithMessage("Sekurang-kurangnya satu item diperlukan");
            }

        }

        public class Handler(MyStoreDbContext context) : IRequestHandler<Command, Result<Response>>
        {
            private readonly IValidator<Command> validator = new Validator(context);
            public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
            {
                var entity = new Stok_TerimaanStok
                {
                    NoRujukan = request.NoRujukan,
                    NamaKakitangan = request.NamaKakitangan,
                    JenisTerimaanId = request.JenisTerimaanId,
                    NamaPembekal = request.NamaPembekal,
                    TarikhLO = request.TarikhLO,
                    NoLO = request.NoLO,
                    TarikhDO = request.TarikhDO,
                    NoDO = request.NoDO,
                    TarikhTerima = request.TarikhTerima,
                    MaklumatPengangkutan = request.MaklumatPengangkutan,
                    Catatan = request.Catatan,
                    StatusId = (int)StatusTypeEnum.Draft,
                    TerimaanStokDetails = request.Details.Select(d => new Stok_TerimaanStokDetail
                    {
                        StokEntitiId = d.StokEntitiId,
                        Kuantiti = d.Kuantiti,
                        HargaPerUnit = d.HargaPerUnit,
                        JumlahHarga = d.Kuantiti * d.HargaPerUnit,
                        TerimaanStokDetailGuid = Guid.NewGuid()
                    }).ToList()
                };

                entity.SetCreated("StoreUser");
                context.TerimaanStok.Add(entity);
                await context.SaveChangesAsync(cancellationToken);

                // Add Log
                var log = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Stok_TerimaanStok, // Ensure this exists in your Enum
                    EntityId = entity.Id,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Rekod Terimaan Stok dicipta",
                    SYSDATECREATED = DateTime.Now
                };
                log.SetCreated("StoreUser");
                context.ApprovalLogs.Add(log);
                await context.SaveChangesAsync(cancellationToken);

                return Result<Response>.Success(new Response(entity.Id, entity.NoRujukan));
            }

        }
    }
}
