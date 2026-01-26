using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class TropaService : ITropaService
    {
        private readonly GameDbContext _context;

        public TropaService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CrearTropasAsync(int partidaId, int usuarioId, int nodoId, TipoTropa tipoTropa, int cantidad)
        {
            var jugador = await _context.PartidaJugadores
                .FirstOrDefaultAsync(pj => pj.PartidaId == partidaId && pj.UsuarioId == usuarioId);

            if (jugador == null || jugador.Bitcoins < cantidad)
                return false;

            jugador.Bitcoins -= cantidad;

            var nodoPartida = await _context.NodoPartidas
                .FirstOrDefaultAsync(np => np.PartidaId == partidaId && np.NodoId == nodoId);

            var tropa = new Tropa
            {
                Tipo = tipoTropa,
                Cantidad = cantidad,
                NodoPartidaId = nodoPartida.Id
            };

            _context.Tropas.Add(tropa);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EnviarTropasAsync(int partidaId, int usuarioId, int nodoOrigenId, int nodoDestinoId, TipoTropa tipoTropa, int cantidad)
        {
            var nodoOrigen = await _context.NodoPartidas
                .Include(np => np.Tropas)
                .FirstOrDefaultAsync(np => np.PartidaId == partidaId && np.NodoId == nodoOrigenId);

            var tropaDisponible = nodoOrigen?.Tropas
                .FirstOrDefault(t => t.Tipo == tipoTropa && t.Cantidad >= cantidad);

            if (tropaDisponible == null)
                return false;

            tropaDisponible.Cantidad -= cantidad;

            var movimiento = new MovimientoTropa
            {
                PartidaId = partidaId,
                NodoOrigenId = nodoOrigenId,
                NodoDestinoId = nodoDestinoId,
                FechaLlegada = DateTime.UtcNow.AddSeconds(30)
            };

            _context.MovimientoTropas.Add(movimiento);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Tropa>> ObtenerTropasPorNodoAsync(int nodoPartidaId)
        {
            return await _context.Tropas
                .Where(t => t.NodoPartidaId == nodoPartidaId)
                .ToListAsync();
        }

        public async Task<bool> MoverTropasAsync(int movimientoId)
        {
            var movimiento = await _context.MovimientoTropas
                .Include(m => m.Tropa)
                .FirstOrDefaultAsync(m => m.Id == movimientoId);

            if (movimiento == null || movimiento.FechaLlegada > DateTime.UtcNow)
                return false;

            var nodoDestino = await _context.NodoPartidas
                .FirstOrDefaultAsync(np => np.PartidaId == movimiento.PartidaId && np.NodoId == movimiento.NodoDestinoId);

            var tropa = new Tropa
            {
                Tipo = movimiento.Tropa.Tipo,
                Cantidad = movimiento.Tropa.Cantidad,
                NodoPartidaId = nodoDestino.Id
            };

            _context.Tropas.Add(tropa);
            movimiento.Estado = EstadoMovimiento.Completado;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}