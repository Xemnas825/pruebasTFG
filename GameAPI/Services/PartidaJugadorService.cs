using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class PartidaJugadorService : IPartidaJugadorService
    {
        private readonly GameDbContext _context;

        public PartidaJugadorService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<PartidaJugador>> ObtenerJugadoresPartidaAsync(int partidaId)
        {
            return await _context.PartidaJugadores
                .Where(pj => pj.PartidaId == partidaId)
                .Include(pj => pj.Usuario)
                .Include(pj => pj.NodoBase)
                .ToListAsync();
        }

        public async Task<PartidaJugador?> ObtenerPartidaJugadorAsync(int id)
        {
            return await _context.PartidaJugadores
                .Include(pj => pj.Usuario)
                .Include(pj => pj.Partida)
                .Include(pj => pj.NodoBase)
                .FirstOrDefaultAsync(pj => pj.Id == id);
        }

        public async Task<bool> ActualizarBitcoinsAsync(int id, int bitcoins)
        {
            var partidaJugador = await _context.PartidaJugadores.FindAsync(id);
            if (partidaJugador == null)
                return false;

            partidaJugador.Bitcoins = bitcoins;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActualizarEstadoAsync(int id, EstadoJugador estado)
        {
            var partidaJugador = await _context.PartidaJugadores.FindAsync(id);
            if (partidaJugador == null)
                return false;

            partidaJugador.Estado = estado;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}