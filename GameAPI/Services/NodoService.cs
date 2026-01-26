using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class NodoService : INodoService
    {
        private readonly GameDbContext _context;

        public NodoService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<NodoPartida>> ObtenerNodosPartidaAsync(int partidaId)
        {
            return await _context.NodoPartidas
                .Where(np => np.PartidaId == partidaId)
                .Include(np => np.Nodo)
                .Include(np => np.Controlador)
                .Include(np => np.Tropas)
                .ToListAsync();
        }

        public async Task<Nodo?> ObtenerNodoAsync(int id)
        {
            return await _context.Nodos
                .Include(n => n.Mapa)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<NodoPartida?> ObtenerNodoPartidaAsync(int partidaId, int nodoId)
        {
            return await _context.NodoPartidas
                .Include(np => np.Nodo)
                .Include(np => np.Controlador)
                .Include(np => np.Tropas)
                .FirstOrDefaultAsync(np => np.PartidaId == partidaId && np.NodoId == nodoId);
        }
    }
}