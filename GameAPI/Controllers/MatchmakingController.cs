using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchmakingController : ControllerBase
    {
        private readonly IMatchmakingService _matchmakingService;

        public MatchmakingController(IMatchmakingService matchmakingService)
        {
            _matchmakingService = matchmakingService;
        }

        [HttpPost("buscar")]
        public async Task<ActionResult<Partida>> BuscarPartida([FromBody] BuscarPartidaRequest request)
        {
            var partida = await _matchmakingService.BuscarOponente(request.UsuarioId, request.MapaId);
            return Ok(partida);
        }

        [HttpPost("cancelar")]
        public async Task<ActionResult<bool>> CancelarBusqueda([FromBody] CancelarBusquedaRequest request)
        {
            var resultado = await _matchmakingService.CancelarBusqueda(request.UsuarioId);
            return Ok(resultado);
        }

        [HttpGet("jugadores-esperando")]
        public async Task<ActionResult<List<Usuario>>> ObtenerJugadoresEnBusqueda()
        {
            var jugadores = await _matchmakingService.ObtenerJugadoresEnBusqueda();
            return Ok(jugadores);
        }
    }
}