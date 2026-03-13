using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace IMAS.API.Features.stok_pindahan_bungkusan
{
    public static class CreatePindahanBungkusan
    {
        
        public record Command(
            string Refno,
            int? PindahanStokId,
            int? RefNoStor,
            DateTime TarikhMohon,
            int? PegMohonId,
            string StorMohon,
            string StorPengeluar,
            string? Catatan,
            List<DetailCommand> Details
        ) : IRequest<Result<Response>>;

        public record DetailCommand(
            int StoreId,
            decimal? KuantitiDiBungkus,
            string? MaklumatPembungkusan,
            string? MaklumatPenghantaran,
            string? Catatan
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


                RuleFor(x => x.StorMohon)
                    .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");
                RuleFor(x => x.StorPengeluar)
                    .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");

                RuleFor(x => x.Catatan)
                     .MaximumLength(500).WithMessage("Catatan maksimum 500 aksara");

                RuleFor(x => x.Details)
                     .NotEmpty().WithMessage("Sila tambah sekurang-kurangnya satu item stok");

                RuleFor(x => x.TarikhMohon)
                    .NotEmpty().WithMessage("Tarikh Mohon diperlukan");



                RuleForEach(x => x.Details).ChildRules(detail =>
                {

                    detail.RuleFor(d => d.KuantitiDiBungkus)
                        .GreaterThan(0).WithMessage("Kuantiti minta mesti lebih daripada 0");
                    /*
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
                    */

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


                // Create header
                var entity = new Stok_PindahanBungkusan
                {
                    Refno = request.Refno,
                    PindahanStokId = request.PindahanStokId,
                    RefNoStor = request.RefNoStor,
                    TarikhMohon = request.TarikhMohon,
                    PegMohonId = request.PegMohonId,
                    StorMohon = request.StorMohon,
                    StorPengeluar = request.StorPengeluar,
                    Catatan = request.Catatan,
                    StatusId = 1,

                    IsActive = true,
                    ISDELETED = false,
                };

                foreach (var d in request.Details)
                {
                    entity?.Details?.Add(new Stok_PindahanBungkusanDetail
                    {
                        PindahanBungkusan = entity,
                        StoreId = d.StoreId,
                        KuantitiDiBungkus = d.KuantitiDiBungkus,
                        MaklumatPembungkusan = d.MaklumatPembungkusan,
                        MaklumatPenghantaran = d.MaklumatPenghantaran,
                        Catatan = d.Catatan,
                        Status = 1,
                        ISDELETED = false
                    });
                }

                entity?.SetCreated("StoreUser");
                context.Add(entity);
                await context.SaveChangesAsync(cancellationToken);


                // Create approval log
                var initialLog = new ApprovalLog
                {
                    EntityTypeId = (int)EntityTypeEnum.Stok_PindahanBungkusan,
                    EntityId = entity?.Id ?? 0,
                    ActionType = StatusTypeEnum.Draft,
                    Comments = "Permohonan Pembungkusan Stok antara Stor dicipta",
                    SYSDATECREATED = DateTime.Now
                };
                initialLog.SetCreated("System");
                context.ApprovalLogs.Add(initialLog);
                await context.SaveChangesAsync(cancellationToken);

 

                return Result<Response>.Success(new Response(entity.Id, entity.Refno));

            }
        }
    }
}