using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EquipamentosApi.DTOs;
using EquipamentosApi.Services.Interfaces;

namespace EquipamentosApi.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EquipamentosController : ControllerBase {
        private readonly IEquipamentoService _service;

        public EquipamentosController(IEquipamentoService service) {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<EquipamentoDto>>> GetAll() {
            var equipamentos = await _service.GetAllAsync();
            return Ok(equipamentos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipamentoDto>> GetById(Guid id) {
            var equipamento = await _service.GetByIdAsync(id);
            if (equipamento == null) return NotFound();
            return Ok(equipamento);
        }

        [HttpPost]
        public async Task<ActionResult<EquipamentoDto>> Create([FromBody] CreateEquipamentoDto dto) {
            try {
                var equipamento = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = equipamento.Id }, equipamento);
            } catch (InvalidOperationException ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipamentoDto>> Update(Guid id, [FromBody] UpdateEquipamentoDto dto) {
            try {
                var equipamento = await _service.UpdateAsync(id, dto);
                if (equipamento == null) return NotFound();
                return Ok(equipamento);
            } catch (InvalidOperationException ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}/historico")]
        public async Task<ActionResult<List<HistoricoDto>>> GetHistorico(Guid id) {
            var historico = await _service.GetHistoricoAsync(id);
            return Ok(historico);
        }
    }
}