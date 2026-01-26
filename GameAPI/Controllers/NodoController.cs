using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NodoController : ControllerBase
    {
        private readonly INodoService _nodoService;

        public NodoController(INodoService nodoService)
        {
            _nodoService = nodoService;
        }

        [HttpGet("partida/{partidaId}")]
        public async Task<ActionResult<List<NodoPartida>>> ObtenerNodosPartida(int partidaId)
        {
            var nodos = await _nodoService.ObtenerNodosPartidaAsync(partidaId);
            return Ok(nodos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Nodo>> ObtenerNodo(int id)
        {
            var nodo = await _nodoService.ObtenerNodoAsync(id);
            if (nodo == null)
                return NotFound();
            return Ok(nodo);
        }
    }
}