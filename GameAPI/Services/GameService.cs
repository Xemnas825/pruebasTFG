using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class GameService : IGameService
    {
        private readonly GameDbContext _context;

        public GameService(GameDbContext context)
        {
            _context = context;
        }

        public async Task<Partida> CrearPartidaAsync(int usuarioId, int mapaId)
        {
            var partida = new Partida
            {
                MapaId = mapaId,
                Estado = EstadoPartida.Esperando
            };

            _context.Partidas.Add(partida);
            await _context.SaveChangesAsync();

            await UnirsePartidaAsync(partida.Id, usuarioId);
            return partida;
        }

        public async Task<bool> UnirsePartidaAsync(int partidaId, int usuarioId)
        {
            var partida = await _context.Partidas
                .Include(p => p.Jugadores)
                .FirstOrDefaultAsync(p => p.Id == partidaId);

            if (partida == null || partida.Estado != EstadoPartida.Esperando || partida.Jugadores.Count >= 2)
                return false;

            var partidaJugador = new PartidaJugador
            {
                PartidaId = partidaId,
                UsuarioId = usuarioId,
                Bitcoins = 10
            };

            _context.PartidaJugadores.Add(partidaJugador);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IniciarPartidaAsync(int partidaId)
        {
            var partida = await _context.Partidas
                .Include(p => p.Jugadores)
                .Include(p => p.Mapa)
                .ThenInclude(m => m.Nodos)
                .FirstOrDefaultAsync(p => p.Id == partidaId);

            if (partida == null || partida.Jugadores.Count != 2)
                return false;

            partida.Estado = EstadoPartida.EnCurso;
            
            // Inicializar nodos de la partida
            foreach (var nodo in partida.Mapa.Nodos)
            {
                var nodoPartida = new NodoPartida
                {
                    PartidaId = partidaId,
                    NodoId = nodo.Id
                };
                _context.NodoPartidas.Add(nodoPartida);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EnviarTropasAsync(int partidaId, int usuarioId, int nodoOrigenId, int nodoDestinoId, TipoTropa tipoTropa, int cantidad)
        {
            // Lógica para enviar tropas
            var movimiento = new MovimientoTropa
            {
                PartidaId = partidaId,
                NodoOrigenId = nodoOrigenId,
                NodoDestinoId = nodoDestinoId,
                FechaLlegada = DateTime.UtcNow.AddSeconds(30) // 30 segundos de viaje
            };

            _context.MovimientoTropas.Add(movimiento);
            await _context.SaveChangesAsync();
            return true;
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

        public async Task<Partida?> ObtenerPartidaAsync(int partidaId)
        {
            return await _context.Partidas
                .Include(p => p.Jugadores)
                .ThenInclude(pj => pj.Usuario)
                .Include(p => p.NodosPartida)
                .ThenInclude(np => np.Tropas)
                .FirstOrDefaultAsync(p => p.Id == partidaId);
        }

        public async Task<List<Partida>> ObtenerPartidasDisponiblesAsync()
        {
            return await _context.Partidas
                .Where(p => p.Estado == EstadoPartida.Esperando)
                .Include(p => p.Jugadores)
                .ToListAsync();
        }
    }
}