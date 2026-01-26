using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidaJugadorController : ControllerBase
    {
        private readonly IPartidaJugadorService _partidaJugadorService;

        public PartidaJugadorController(IPartidaJugadorService partidaJugadorService)
        {
            _partidaJugadorService = partidaJugadorService;
        }

        [HttpGet("partida/{partidaId}")]
        public async Task<ActionResult<List<PartidaJugador>>> ObtenerJugadoresPartida(int partidaId)
        {
            var jugadores = await _partidaJugadorService.ObtenerJugadoresPartidaAsync(partidaId);
            return Ok(jugadores);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PartidaJugador>> ObtenerPartidaJugador(int id)
        {
            var partidaJugador = await _partidaJugadorService.ObtenerPartidaJugadorAsync(id);
            if (partidaJugador == null)
                return NotFound();
            return Ok(partidaJugador);
        }

        [HttpPut("{id}/bitcoins")]
        public async Task<ActionResult<bool>> ActualizarBitcoins(int id, [FromBody] ActualizarBitcoinsRequest request)
        {
            var resultado = await _partidaJugadorService.ActualizarBitcoinsAsync(id, request.Bitcoins);
            return Ok(resultado);
        }
    }
}