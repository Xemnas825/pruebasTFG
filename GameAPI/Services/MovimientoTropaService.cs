using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class MovimientoTropaService : IMovimientoTropaService
    {
        private readonly GameDbContext _context;

        public MovimientoTropaService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<List<MovimientoTropa>> ObtenerMovimientosPartidaAsync(int partidaId)
        {
            return await _context.MovimientoTropas
                .Where(mt => mt.PartidaId == partidaId)
                .Include(mt => mt.NodoOrigen)
                .Include(mt => mt.NodoDestino)
                .Include(mt => mt.Tropa)
                .OrderByDescending(mt => mt.FechaInicio)
                .ToListAsync();
        }

        public async Task<MovimientoTropa?> ObtenerMovimientoAsync(int id)
        {
            return await _context.MovimientoTropas
                .Include(mt => mt.NodoOrigen)
                .Include(mt => mt.NodoDestino)
                .Include(mt => mt.Tropa)
                .FirstOrDefaultAsync(mt => mt.Id == id);
        }

        public async Task<bool> ProcesarMovimientoAsync(int movimientoId)
        {
            var movimiento = await _context.MovimientoTropas
                .Include(mt => mt.Tropa)
                .FirstOrDefaultAsync(mt => mt.Id == movimientoId);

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

        public async Task<List<MovimientoTropa>> ObtenerMovimientosActivosAsync()
        {
            return await _context.MovimientoTropas
                .Where(mt => mt.Estado == EstadoMovimiento.EnTransito && mt.FechaLlegada <= DateTime.UtcNow)
                .Include(mt => mt.Tropa)
                .ToListAsync();
        }
    }
}