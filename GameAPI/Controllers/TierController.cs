using Microsoft.AspNetCore.Mvc;
using GameAPI.Services;
using GameAPI.Models;

namespace GameAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TierController : ControllerBase
    {
        private readonly ITierService _tierService;

        public TierController(ITierService tierService)
        {
            _tierService = tierService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Tier>>> ObtenerTiers()
        {
            var tiers = await _tierService.ObtenerTiersAsync();
            return Ok(tiers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tier>> ObtenerTier(int id)
        {
            var tier = await _tierService.ObtenerTierAsync(id);
            if (tier == null)
                return NotFound();
            return Ok(tier);
        }
    }
}