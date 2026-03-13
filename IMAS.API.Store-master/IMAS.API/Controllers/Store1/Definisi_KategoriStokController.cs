using IMAS_API_Example.Features.definisi_kategori_stok;
using IMAS_API_Example.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Definisi_KategoriStokController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllKategoriStok.Response>>> GetAll(
            [FromQuery] DataGridRequest request,
            [FromQuery] string? viewType = null,
            [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllKategoriStok.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdKategoriStok.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdKategoriStok.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateKategoriStok.Response>> Create(CreateKategoriStok.Command command)
        {
            var result = await sender.Send(command);
            if (result.IsSuccess == false)
            {
                return BadRequest(result?.Error);
            }

            if (result == null)
            {
                return BadRequest(new { status = "error", errorMessage = "Invalid data" });
            }
            //return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            return Created($"/api/Definisi_KategoriStok{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateKategoriStok.Response>> Update(int id, UpdateKategoriStok.Command command)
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

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, int jenisKelulusan, string Komen)
        {
            var result = await sender.Send(new DeleteKategoriStok.Command(id, jenisKelulusan, Komen));
            return Ok(result);
        }
    }
}