using IMAS_API_Example.Features.definisi_jenis_peruntukan;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Definisi_JenisPeruntukanController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllJenisPeruntukan.Response>>> GetAll(
            [FromQuery] DataGridRequest request,
            [FromQuery] string? viewType = null,
            [FromQuery] int? currentUserId = null)
        {
            var result = await sender.Send(new GetAllJenisPeruntukan.Query { Request = request, ViewType = viewType, CurrentUserId = currentUserId });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdJenisPeruntukan.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdJenisPeruntukan.Query(id));
            if (result == null)
            {
                return NotFound($"Entity with ID {id} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CreateJenisPeruntukan.Response>> Create(CreateJenisPeruntukan.Command command)
        {
            var result = await sender.Send(command);
            if (result.IsSuccess == false)
            {
                return BadRequest(result?.Error);
            }

            if (result == null)
            {
                return BadRequest(new {status = "error", errorMessage = "Invalid data"});
            }

            return Created($"/api/Definisi_JenisPeruntukan{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateJenisPeruntukan.Response>> Update(int id, UpdateJenisPeruntukan.Command command)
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
            var result = await sender.Send(new DeleteJenisPeruntukan.Command(id, jenisKelulusan, Komen));
            return Ok(result);
        }
    }
}
