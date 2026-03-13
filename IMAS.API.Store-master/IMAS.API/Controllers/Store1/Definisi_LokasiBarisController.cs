using IMAS_API_Example.Features.definisi_lokasi_baris;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Definisi_LokasiBarisController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllLokasiBaris.Response>>> GetAll(
    [FromQuery] DataGridRequest request,
    [FromQuery] string? viewType = null,
    [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllLokasiBaris.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdLokasiBaris.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdLokasiBaris.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateLokasiBaris.Response>> Create(CreateLokasiBaris.Command command)
        {
            var result = await sender.Send(command);
            if (result == null)
            {
                return BadRequest("Invalid data.");
            }
            // if (result.Id == null)
            // {
            //     return BadRequest("ID cannot be empty.");
            // }
            //return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            return Created($"/api/Definisi_LokasiBaris{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateLokasiBaris.Response>> Update(int id, UpdateLokasiBaris.Command command)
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
            var result = await sender.Send(new DeleteLokasiBaris.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
