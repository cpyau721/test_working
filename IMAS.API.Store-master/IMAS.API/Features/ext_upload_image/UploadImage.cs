//using IMAS.API.Shared.Services;
//using IMAS_API_Example.Shared.Infrastructure.Persistence;
//using MediatR;

//namespace IMAS.API.Features.ext_upload_image
//{
//    public class UploadImage
//    {
//        public class Command : IRequest<Result<Response>>
//        {
//            public IFormFile File { get; set; }
//            public int? StokId { get; set; }
//        }

//        public record Response(string FileName, string FileUrl, long FileSize);

//        public record Result<T>
//        {
//            public bool IsSuccess { get; private set; }
//            public T? Value { get; private set; }
//            public object? Error { get; private set; }

//            private Result() { }

//            public static Result<T> Success(T value) => new()
//            {
//                IsSuccess = true,
//                Value = value
//            };

//            public static Result<T> ValidationFailure(string errorMessage) => new()
//            {
//                IsSuccess = false,
//                Error = new { error = errorMessage }
//            };

//            public static Result<T> Failure(string errorCode, string errorMessage) => new()
//            {
//                IsSuccess = false,
//                Error = new
//                {
//                    code = errorCode,
//                    error = errorMessage
//                }
//            };
//        }

//        public class Handler : IRequestHandler<Command, Result<Response>>
//        {
//            private readonly IImageService _imageService;
//            private readonly MyStoreDbContext _context;

//            public Handler(IImageService imageService, MyStoreDbContext context)
//            {
//                _imageService = imageService;
//                _context = context;
//            }

//            public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken)
//            {
//                try
//                {
//                    // Upload image
//                    var (fileName, fileUrl) = await _imageService.UploadImageAsync(request.File);

//                    // If StokId is provided, update the stok record
//                    if (request.StokId.HasValue)
//                    {
//                        var stok = await _context.Stok.FindAsync(request.StokId.Value);
//                        if (stok != null)
//                        {
//                            // Delete old image if exists
//                            if (!string.IsNullOrEmpty(stok.ImageFilename))
//                            {
//                                await _imageService.DeleteImageAsync(stok.ImageFilename);
//                            }

//                            stok.ImageFilename = fileName;
//                            stok.ImageUrl = fileUrl;
//                            stok.SetModified("StoreUser");

//                            await _context.SaveChangesAsync(cancellationToken);
//                        }
//                    }

//                    var response = new Response(fileName, fileUrl, request.File.Length);
//                    return Result<Response>.Success(response);
//                }
//                catch (Exception ex)
//                {
//                    return Result<Response>.Failure("IMAGE_UPLOAD_ERROR", ex.Message);
//                }
//            }
//        }
//    }
//}
