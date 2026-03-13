using IMAS.API.Features.stok_pindahan_stok;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[controller]")]
    public class Stok_PindahanStokController(ISender sender) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllPindahanStok.Response>>> GetAll([FromQuery] DataGridRequest request)
        {
            var result = await sender.Send(new GetAllPindahanStok.Query { Request = request });
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdPindahanStok.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdPindahanStok.Query(id));

            if (result == null)
            {
                return NotFound($"Permohonan Pengeluaran Stok antara Sor dengan ID {id} tidak dijumpai.");
            }

            return Ok(result);
        }






        [HttpPost]
        public async Task<ActionResult<CreatePindahanStok.Response>> Create([FromBody] CreatePindahanStok.Command command)
        {
            var result = await sender.Send(command);

            return Created($"/api/Stok_PindahanStok/{result.Value?.Id}", result);
        }


        [HttpPost("multi")]
        public async Task<ActionResult<CreatePindahanStok.Response>> CreateMulti([FromBody] CreatePindahanStokWithBungkusan.Command command)
        {
            var result = await sender.Send(command);

            return Created($"/api/Stok_PindahanStok/{result.Value?.Id}", result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UpdatePindahanStok.Response>> Update(int id, UpdatePindahanStok.Command command)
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
            return Ok(result);
        }

        [HttpPut("multi/{id}")]
        public async Task<ActionResult<UpdatePindahanStok.Response>> UpdateMulti(int id, UpdatePindahanStokWithBungkusan.Command command)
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
            return  Ok(result); 
        }


        [HttpPut("status/{id}")]
        public async Task<ActionResult<UpdatePindahanStokStatus.Response>> UpdateStatus(int id, UpdatePindahanStokStatus.Command command)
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
            return Ok(result);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var result = await sender.Send(new DeletePindahanStok.Command(id));

            if (!result)
                return NotFound($"Permohonan Pengeluaran Stok antara stor dengan ID {id} tidak dijumpai atau tidak boleh dipadamkan.");

            return NoContent();
        }


    }
}