using FluentValidation;
using IMAS.API.Shared.Domain.Store1;
using IMAS.API.Shared.Helper;
using IMAS.API.Shared.Models;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IMAS.API.Features.stok_pindahan_stok
{
    public static class UpdatePindahanStokStatus
    {
        public record Command(
            int Id,
            int StatusId
        ) : IRequest<Result<Response>>;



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

                RuleFor(x => x.StatusId)
                     .GreaterThan(0).WithMessage("StatusId diperlukan");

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
                        .FirstOrDefaultAsync(x => x.Id == request.Id && x.ISDELETED == false, cancellationToken);

                    if (entity == null)
                    {
                        return Result<Response>.Failure("NOT_FOUND", "Pindahan Stok tidak dijumpai");
                    }

                    // UPDATE HEADER
                    var (statusId, actionType, isActive) = ApprovalUpdateMapper.UpdateStatus(request.StatusId);

                    entity.StatusId = statusId;
                    entity.IsActive = isActive;
                    entity.SetModified("System");


                    await context.SaveChangesAsync(cancellationToken);
                    await transaction.CommitAsync(cancellationToken);

                    return Result<Response>.Success(new Response(entity.Id, entity.Refno));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(cancellationToken);

                    return Result<Response>.Failure(
                        "UPDATE_ERROR",
                        $"Gagal mengemaskini Pindahan Stok Status: {ex.Message}"
                    );
                }
            }
        }
    }
}