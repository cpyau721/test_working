using IMAS_API_Example.Features.keluaran.keluaran_stok;
using IMAS_API_Example.Shared.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IMAS.API.Controllers.Store1
{
    [ApiController]
    [Route("api/[Controller]")]
    public class Keluaran_KeluaranStokController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Get all Pengeluaran Stok with pagination and filtering
        /// </summary>
        /// <param name="request">DataGrid request parameters</param>
        /// <param name="viewType">Filter by status: "new", "review", "approve", "rejected", "completed"</param>
        /// <param name="currentUserId">Current user ID for filtering</param>
        /// <param name="storEntitiId">Filter by specific store</param>
        [HttpGet]
        public async Task<ActionResult<DataGridResponse<GetAllKeluaranStok.Response>>> GetAll(
            [FromQuery] DataGridRequest request,
            [FromQuery] string? viewType = null,
            [FromQuery] int? currentUserId = null,
            [FromQuery] int? storEntitiId = null)
        {
            var result = await sender.Send(new GetAllKeluaranStok.Query
            {
                Request = request,
                ViewType = viewType,
                CurrentUserId = currentUserId,
                StorEntitiId = storEntitiId
            });
            return Ok(result);
        }

        /// <summary>
        /// Get Pengeluaran Stok by ID with full details
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdKeluaranStok.Response>> GetById(int id)
        {
            var result = await sender.Send(new GetByIdKeluaranStok.Query(id));
            if (result == null)
            {
                return NotFound($"Permohonan Pengeluaran Stok dengan ID {id} tidak dijumpai.");
            }
            return Ok(result);
        }

        /// <summary>
        /// Create new Pengeluaran Stok application
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<CreateKeluaranStok.Response>> Create(CreateKeluaranStok.Command command)
        {
            var result = await sender.Send(command);
            if (result == null)
            {
                return BadRequest("Data tidak sah.");
            }
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }
            return Created($"/api/Keluaran_KeluaranStok/{result.Value?.Id}", result.Value);
        }

        /// <summary>
        /// Update Pengeluaran Stok application (including approval workflow)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<UpdateKeluaranStok.Response>> Update(int id, UpdateKeluaranStok.Command command)
        {
            if (id != command.Id)
            {
                return BadRequest("ID dalam URL dan ID dalam body tidak sepadan.");
            }
            var result = await sender.Send(command);
            if (result == null)
            {
                return NotFound($"Permohonan Pengeluaran Stok dengan ID {id} tidak dijumpai.");
            }
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }
            return Ok(result.Value);
        }

        /// <summary>
        /// Delete Pengeluaran Stok application (soft delete)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, int jenisKelulusan, string Komen)
        {
            var result = await sender.Send(new DeleteKeluaranStok.Command(id, jenisKelulusan, Komen));
            if (!result)
            {
                return NotFound($"Permohonan Pengeluaran Stok dengan ID {id} tidak dijumpai atau tidak boleh dipadamkan.");
            }
            return NoContent();
        }

        /// <summary>
        /// Get available stocks for a specific store (for "Pilih Stok" modal)
        /// </summary>
        /// <param name="storEntitiId">Store Entity ID</param>
        /// <param name="request">DataGrid request parameters</param>
        [HttpGet("available-stok/{storEntitiId}")]
        public async Task<ActionResult<DataGridResponse<GetAvailableStokByStore.Response>>> GetAvailableStok(
            int storEntitiId,
            [FromQuery] DataGridRequest request)
        {
            var result = await sender.Send(new GetAvailableStokByStore.Query
            {
                StorEntitiId = storEntitiId,
                Request = request
            });
            return Ok(result);
        }
    }
}
