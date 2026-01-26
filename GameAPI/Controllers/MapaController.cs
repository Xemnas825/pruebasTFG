using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MapaController : ControllerBase
    {
        private readonly IMapaService _mapaService;

        public MapaController(IMapaService mapaService)
        {
            _mapaService = mapaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Mapa>>> ObtenerMapas()
        {
            try
            {
                var mapas = await _mapaService.ObtenerMapasAsync();
                return Ok(mapas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Mapa>> ObtenerMapa(int id)
        {
            var mapa = await _mapaService.ObtenerMapaAsync(id);
            if (mapa == null)
                return NotFound();
            return Ok(mapa);
        }

        [HttpGet("{id}/nodos")]
        public async Task<ActionResult<List<Nodo>>> ObtenerNodosMapa(int id)
        {
            var nodos = await _mapaService.ObtenerNodosMapaAsync(id);
            return Ok(nodos);
        }
    }
}