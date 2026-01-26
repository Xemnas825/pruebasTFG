using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MovimientoTropaController : ControllerBase
    {
        private readonly IMovimientoTropaService _movimientoService;

        public MovimientoTropaController(IMovimientoTropaService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        [HttpGet("partida/{partidaId}")]
        public async Task<ActionResult<List<MovimientoTropa>>> ObtenerMovimientosPartida(int partidaId)
        {
            var movimientos = await _movimientoService.ObtenerMovimientosPartidaAsync(partidaId);
            return Ok(movimientos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovimientoTropa>> ObtenerMovimiento(int id)
        {
            var movimiento = await _movimientoService.ObtenerMovimientoAsync(id);
            if (movimiento == null)
                return NotFound();
            return Ok(movimiento);
        }

        [HttpPost("procesar/{movimientoId}")]
        public async Task<ActionResult<bool>> ProcesarMovimiento(int movimientoId)
        {
            var resultado = await _movimientoService.ProcesarMovimientoAsync(movimientoId);
            return Ok(resultado);
        }
    }
}