using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class NodoPartidaService : INodoPartidaService
    {
        private readonly GameDbContext _context;

        public NodoPartidaService(GameDbContext context)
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

        public async Task<NodoPartida?> ObtenerNodoPartidaAsync(int id)
        {
            return await _context.NodoPartidas
                .Include(np => np.Nodo)
                .Include(np => np.Controlador)
                .Include(np => np.Tropas)
                .FirstOrDefaultAsync(np => np.Id == id);
        }

        public async Task<bool> CambiarControladorAsync(int id, int? controladorId)
        {
            var nodoPartida = await _context.NodoPartidas.FindAsync(id);
            if (nodoPartida == null)
                return false;

            nodoPartida.ControladorId = controladorId;
            nodoPartida.FechaConquista = controladorId.HasValue ? DateTime.UtcNow : null;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConquistarNodoAsync(int nodoPartidaId, int conquistadorId)
        {
            var nodoPartida = await _context.NodoPartidas.FindAsync(nodoPartidaId);
            if (nodoPartida == null)
                return false;

            nodoPartida.ControladorId = conquistadorId;
            nodoPartida.FechaConquista = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}