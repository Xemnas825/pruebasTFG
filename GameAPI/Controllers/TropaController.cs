using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TropaController : ControllerBase
    {
        private readonly ITropaService _tropaService;

        public TropaController(ITropaService tropaService)
        {
            _tropaService = tropaService;
        }

        [HttpPost("crear")]
        public async Task<ActionResult<bool>> CrearTropas([FromBody] CrearTropasRequest request)
        {
            var resultado = await _tropaService.CrearTropasAsync(
                request.PartidaId, 
                request.UsuarioId, 
                request.NodoId, 
                request.TipoTropa, 
                request.Cantidad);
            return Ok(resultado);
        }

        [HttpPost("enviar")]
        public async Task<ActionResult<bool>> EnviarTropas([FromBody] EnviarTropasRequest request)
        {
            var resultado = await _tropaService.EnviarTropasAsync(
                request.PartidaId, 
                request.UsuarioId, 
                request.NodoOrigenId, 
                request.NodoDestinoId, 
                request.TipoTropa, 
                request.Cantidad);
            return Ok(resultado);
        }

        [HttpGet("nodo/{nodoPartidaId}")]
        public async Task<ActionResult<List<Tropa>>> ObtenerTropasPorNodo(int nodoPartidaId)
        {
            var tropas = await _tropaService.ObtenerTropasPorNodoAsync(nodoPartidaId);
            return Ok(tropas);
        }
    }
}