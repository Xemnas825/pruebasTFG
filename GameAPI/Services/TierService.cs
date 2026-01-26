using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class TierService : ITierService
    {
        private readonly GameDbContext _context;

        public TierService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tier>> ObtenerTiersAsync()
        {
            return await _context.Tiers
                .OrderBy(t => t.PuntosMinimos)
                .ToListAsync();
        }

        public async Task<Tier?> ObtenerTierAsync(int id)
        {
            return await _context.Tiers
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}