using IMAS_API_Example.Features.stor.stor_entiti;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Stor_StorEntitiController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllStorEntiti.Response>>> GetAll([FromQuery] DataGridRequest request)
        {
            var result = await sender.Send(new GetAllStorEntiti.Query { Request = request });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdStorEntiti.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdStorEntiti.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateStorEntiti.Response>> Create(CreateStorEntiti.Command command)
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
            return Created($"/api/Definisi_StorEntiti{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateStorEntiti.Response>> Update(int id, UpdateStorEntiti.Command command)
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
            var result = await sender.Send(new DeleteStorEntiti.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return NoContent();
        }
    }
}
