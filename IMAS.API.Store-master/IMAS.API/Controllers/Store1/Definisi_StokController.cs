using IMAS.API.Features.definisi_stok;
using IMAS.API.Shared.Services;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Definisi_StokController(ISender sender) : ControllerBase
    {
        
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllStok.Response>>> GetAll(
            [FromQuery] DataGridRequest request,
            [FromQuery] string? viewType = null,
            [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllStok.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdStok.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdStok.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateStok.Response>> Create(CreateStok.Command command)
        {
            var result = await sender.Send(command);
            if (result == null)
            {
                return BadRequest("Invalid data.");
            }
            return Created($"/api/Definisi_Stok/{result.Value?.Id}", result);
        }
        //[HttpPost]
        //public async Task<ActionResult<CreateStok.Response>> Create([FromForm] CreateStokDto dto)
        //{
        //    string? imageFilename = null;
        //    string? imageUrl = null;

        //    // Handle image upload in controller BEFORE sending to MediatR
        //    if (dto.Image != null)
        //    {
        //        // Validate image
        //        if (!_imageService.ValidateImage(dto.Image))
        //        {
        //            return BadRequest(new
        //            {
        //                error = "Fail imej tidak sah. Sila muat naik imej dalam format JPG, PNG, GIF atau WEBP dengan saiz maksimum 5MB"
        //            });
        //        }

        //        try
        //        {
        //            var uploadResult = await _imageService.UploadImageAsync(dto.Image);
        //            imageFilename = uploadResult.fileName;
        //            imageUrl = uploadResult.fileUrl;
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest(new
        //            {
        //                error = $"Gagal memuat naik imej: {ex.Message}"
        //            });
        //        }
        //    }

        //    // Now send the command with uploaded file details (not IFormFile)
        //    var command = new CreateStok.Command(
        //        dto.KategoriStokId,
        //        dto.Nama,
        //        dto.Keterangan,
        //        imageFilename,
        //        imageUrl
        //    );

        //    var result = await sender.Send(command);

        //    if (!result.IsSuccess)
        //    {
        //        // If command fails, clean up uploaded image
        //        if (!string.IsNullOrEmpty(imageFilename))
        //        {
        //            await _imageService.DeleteImageAsync(imageFilename);
        //        }
        //        return BadRequest(result.Error);
        //    }

        //    return Created($"/api/Definisi_Stok/{result.Value?.Id}", result);
        //}

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateStok.Response>> Update(int id, UpdateStok.Command command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID in the URL and ID in the body do not match.");
            }
            var result = await sender.Send(command);
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }
        //[HttpPut("{id}")]
        //public async Task<ActionResult<UpdateStok.Response>> Update(int id, [FromForm] UpdateStokDto dto)
        //{
        //    if (id != dto.Id)
        //    {
        //        return BadRequest("ID in the URL and ID in the body do not match.");
        //    }

        //    string? newImageFilename = null;
        //    string? newImageUrl = null;

        //    // Handle image upload in controller BEFORE sending to MediatR
        //    if (dto.Image != null)
        //    {
        //        // Validate image
        //        if (!_imageService.ValidateImage(dto.Image))
        //        {
        //            return BadRequest(new
        //            {
        //                error = "Fail imej tidak sah. Sila muat naik imej dalam format JPG, PNG, GIF atau WEBP dengan saiz maksimum 5MB"
        //            });
        //        }

        //        try
        //        {
        //            var uploadResult = await _imageService.UploadImageAsync(dto.Image);
        //            newImageFilename = uploadResult.fileName;
        //            newImageUrl = uploadResult.fileUrl;
        //        }
        //        catch (Exception ex)
        //        {
        //            return BadRequest(new
        //            {
        //                error = $"Gagal memuat naik imej: {ex.Message}"
        //            });
        //        }
        //    }

        //    var command = new UpdateStok.Command(
        //        dto.Id,
        //        dto.KategoriStokId,
        //        dto.Nama,
        //        dto.Keterangan,
        //        dto.JenisKelulusan,
        //        dto.Komen,
        //        newImageFilename,
        //        newImageUrl,
        //        dto.DeleteImage
        //    );

        //    try
        //    {
        //        var result = await sender.Send(command);
        //        if (result == null)
        //        {
        //            // If command fails, clean up uploaded image
        //            if (!string.IsNullOrEmpty(newImageFilename))
        //            {
        //                await _imageService.DeleteImageAsync(newImageFilename);
        //            }
        //            return NotFound($"Entity with ID {id} not found.");
        //        }
        //        return Ok(result);
        //    }
        //    catch (Exception)
        //    {
        //        // If command fails, clean up uploaded image
        //        if (!string.IsNullOrEmpty(newImageFilename))
        //        {
        //            await _imageService.DeleteImageAsync(newImageFilename);
        //        }
        //        throw;
        //    }
        //}

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, int jenisKelulusan, string Komen)
        {
            var result = await sender.Send(new DeleteStok.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Accepted(result);
            //return NoContent();
        }

        //[HttpPost("test-upload")]
        //public async Task<ActionResult> TestUpload([FromForm] TestUploadDto dto)
        //{
        //    try
        //    {
        //        Console.WriteLine("=== TEST UPLOAD START ===");

        //        if (dto.Image == null)
        //        {
        //            return Ok(new { message = "No image received" });
        //        }

        //        Console.WriteLine($"File received: {dto.Image.FileName}");
        //        Console.WriteLine($"File size: {dto.Image.Length} bytes");
        //        Console.WriteLine($"Content type: {dto.Image.ContentType}");

        //        // Test validation
        //        var isValid = _imageService.ValidateImage(dto.Image);
        //        Console.WriteLine($"Validation result: {isValid}");

        //        if (!isValid)
        //        {
        //            return Ok(new
        //            {
        //                message = "Validation failed",
        //                fileName = dto.Image.FileName,
        //                fileSize = dto.Image.Length,
        //                contentType = dto.Image.ContentType
        //            });
        //        }

        //        // Test upload
        //        var result = await _imageService.UploadImageAsync(dto.Image);
        //        Console.WriteLine($"Upload successful: {result.fileName}");

        //        return Ok(new
        //        {
        //            message = "Upload successful",
        //            fileName = result.fileName,
        //            fileUrl = result.fileUrl
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Test upload failed" + ex.Message);
        //        return StatusCode(500, new
        //        {
        //            error = ex.Message,
        //            stackTrace = ex.StackTrace,
        //            innerException = ex.InnerException?.Message
        //        });
        //    }
        //}

        public class TestUploadDto
        {
            public IFormFile? Image { get; set; }
        }

        public class CreateStokDto
        {
            public int KategoriStokId { get; set; }
            public string Nama { get; set; } = string.Empty;
            public string Keterangan { get; set; } = string.Empty;
            public IFormFile? Image { get; set; }
        }

        public class UpdateStokDto
        {
            public int Id { get; set; }
            public int KategoriStokId { get; set; }
            public string Nama { get; set; } = string.Empty;
            public string Keterangan { get; set; } = string.Empty;
            public int? JenisKelulusan { get; set; }
            public string? Komen { get; set; }
            public IFormFile? Image { get; set; }
            public bool DeleteImage { get; set; } = false;
        }
    }
}
