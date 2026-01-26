using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidaController : ControllerBase
    {
        private readonly IPartidaService _partidaService;

        public PartidaController(IPartidaService partidaService)
        {
            _partidaService = partidaService;
        }

        [HttpPost("crear")]
        public async Task<ActionResult<Partida>> CrearPartida([FromBody] CrearPartidaRequest request)
        {
            var partida = await _partidaService.CrearPartidaAsync(request.UsuarioId, request.MapaId);
            return Ok(partida);
        }

        [HttpPost("unirse/{partidaId}")]
        public async Task<ActionResult<bool>> UnirsePartida(int partidaId, [FromBody] UnirsePartidaRequest request)
        {
            var resultado = await _partidaService.UnirsePartidaAsync(partidaId, request.UsuarioId);
            return Ok(resultado);
        }

        [HttpPost("iniciar/{partidaId}")]
        public async Task<ActionResult<bool>> IniciarPartida(int partidaId)
        {
            var resultado = await _partidaService.IniciarPartidaAsync(partidaId);
            return Ok(resultado);
        }

        [HttpGet("{partidaId}")]
        public async Task<ActionResult<Partida>> ObtenerPartida(int partidaId)
        {
            var partida = await _partidaService.ObtenerPartidaAsync(partidaId);
            if (partida == null)
                return NotFound();
            return Ok(partida);
        }

        [HttpGet("disponibles")]
        public async Task<ActionResult<List<Partida>>> ObtenerPartidasDisponibles()
        {
            var partidas = await _partidaService.ObtenerPartidasDisponiblesAsync();
            return Ok(partidas);
        }

        [HttpGet("{partidaId}/estado")]
        public async Task<ActionResult<Partida>> ObtenerEstadoPartida(int partidaId)
        {
            var partida = await _partidaService.ObtenerPartidaCompletaAsync(partidaId);
            if (partida == null)
                return NotFound();
            return Ok(partida);
        }

        [HttpPost("matchmaking")]
        public async Task<ActionResult<Partida>> BuscarPartida([FromBody] BuscarPartidaRequest request)
        {
            var partida = await _partidaService.UnirseOCrearPartidaAsync(request.UsuarioId, request.MapaId);
            return Ok(partida);
        }

        [HttpPost("finalizar/{partidaId}")]
        public async Task<ActionResult<bool>> FinalizarPartida(int partidaId, [FromBody] FinalizarPartidaRequest request)
        {
            var resultado = await _partidaService.FinalizarPartidaAsync(partidaId, request.GanadorId);
            return Ok(resultado);
        }
    }
}