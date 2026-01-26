using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class MapaService : IMapaService
    {
        private readonly GameDbContext _context;

        public MapaService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<Mapa>> ObtenerMapasAsync()
        {
            return await _context.Mapas
                .Include(m => m.Nodos)
                .ToListAsync();
        }

        public async Task<Mapa?> ObtenerMapaAsync(int id)
        {
            return await _context.Mapas
                .Include(m => m.Nodos)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<List<Nodo>> ObtenerNodosMapaAsync(int mapaId)
        {
            return await _context.Nodos
                .Where(n => n.MapaId == mapaId)
                .ToListAsync();
        }
    }
}