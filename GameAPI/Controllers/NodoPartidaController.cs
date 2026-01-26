using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;
using GameAPI.DTOs;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NodoPartidaController : ControllerBase
    {
        private readonly INodoPartidaService _nodoPartidaService;

        public NodoPartidaController(INodoPartidaService nodoPartidaService)
        {
            _nodoPartidaService = nodoPartidaService;
        }

        [HttpGet("partida/{partidaId}")]
        public async Task<ActionResult<List<NodoPartida>>> ObtenerNodosPartida(int partidaId)
        {
            var nodos = await _nodoPartidaService.ObtenerNodosPartidaAsync(partidaId);
            return Ok(nodos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NodoPartida>> ObtenerNodoPartida(int id)
        {
            var nodoPartida = await _nodoPartidaService.ObtenerNodoPartidaAsync(id);
            if (nodoPartida == null)
                return NotFound();
            return Ok(nodoPartida);
        }

        [HttpPut("{id}/controlador")]
        public async Task<ActionResult<bool>> CambiarControlador(int id, [FromBody] CambiarControladorRequest request)
        {
            var resultado = await _nodoPartidaService.CambiarControladorAsync(id, request.ControladorId);
            return Ok(resultado);
        }
    }
}