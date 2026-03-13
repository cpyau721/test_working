using IMAS_API_Example.Features.stok.stok_entiti;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Stok_StokEntitiController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllStokEntiti.Response>>> GetAll(
    [FromQuery] DataGridRequest request,
    [FromQuery] string? viewType = null,
    [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllStokEntiti.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdStokEntiti.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdStokEntiti.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateStokEntiti.Response>> Create(CreateStokEntiti.Command command)
        {
            var result = await sender.Send(command);
            if (result == null)
            {
                return BadRequest("Invalid data.");
            }
            return Created($"/api/Definisi_StokEntiti{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateStokEntiti.Response>> Update(int id, UpdateStokEntiti.Command command)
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
            var result = await sender.Send(new DeleteStokEntiti.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
