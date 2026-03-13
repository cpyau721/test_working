using IMAS.API.Features.stok_pindahan_bungkusan;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[controller]")]
    public class Stok_PindahanBungkusanController(ISender sender) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllPindahanBungkusan.Response>>> GetAll([FromQuery] DataGridRequest request)
        {
            var result = await sender.Send(new GetAllPindahanBungkusan.Query { Request = request });
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdPindahanBungkusan.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdPindahanBungkusan.Query(id));

            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpPost]
        public async Task<ActionResult<CreatePindahanBungkusan.Response>> Create(CreatePindahanBungkusan.Command command)
        {
            var result = await sender.Send(command);

            return Created($"/api/Stok_PindahanBungkusan/{result.Value?.Id}", result);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<UpdatePindahanBungkusan.Response>> Update(int id, UpdatePindahanBungkusan.Command command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID dalam URL dan ID dalam body tidak sepadan.");
            }
            var result = await sender.Send(command);
            if (result == null)
            {
                return NotFound($"Permohonan Pengeluaran Stok antara Sor dengan ID {id} tidak dijumpai.");
            }
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }
            return Ok(result.Value);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var result = await sender.Send(new DeletePindahanBungkusan.Command(id));

            if (!result)
                return NotFound($"Permohonan Pengeluaran bungkusan Stok antara stor dengan ID {id} tidak dijumpai atau tidak boleh dipadamkan.");

            return NoContent();
        }


    }
}