using IMAS.API.Features.definisi_status_stok;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Definisi_StatusStokController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllStatusStok.Response>>> GetAll(
            [FromQuery] DataGridRequest request,
            [FromQuery] string? viewType = null,
            [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllStatusStok.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdStatusStok.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdStatusStok.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateStatusStok.Response>> Create(CreateStatusStok.Command command)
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

            return Created($"/api/Definisi_StatusStok{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateStatusStok.Response>> Update(int id, UpdateStatusStok.Command command)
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
            var result = await sender.Send(new DeleteStatusStok.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
