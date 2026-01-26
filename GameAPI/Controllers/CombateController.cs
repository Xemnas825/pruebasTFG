using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CombateController : ControllerBase
    {
        private readonly ICombateService _combateService;

        public CombateController(ICombateService combateService)
        {
            _combateService = combateService;
        }

        [HttpGet("partida/{partidaId}")]
        public async Task<ActionResult<List<Combate>>> ObtenerCombatesPartida(int partidaId)
        {
            var combates = await _combateService.ObtenerCombatesPartidaAsync(partidaId);
            return Ok(combates);
        }

        [HttpGet("{combateId}")]
        public async Task<ActionResult<Combate>> ObtenerCombate(int combateId)
        {
            var combate = await _combateService.ObtenerCombateAsync(combateId);
            if (combate == null)
                return NotFound();
            return Ok(combate);
        }
    }
}