using Microsoft.EntityFrameworkCore;
using GameAPI.Data;
using GameAPI.Models;

namespace GameAPI.Services
{
    public class PartidaService : IPartidaService
    {
        private readonly GameDbContext _context;

        public PartidaService(GameDbContext context)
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

        public async Task<bool> FinalizarPartidaAsync(int partidaId, int ganadorId)
        {
            var partida = await _context.Partidas.FindAsync(partidaId);
            if (partida == null)
                return false;

            partida.Estado = EstadoPartida.Finalizada;
            partida.GanadorId = ganadorId;
            partida.FechaFin = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Partida?> ObtenerPartidaCompletaAsync(int partidaId)
        {
            return await _context.Partidas
                .Include(p => p.Jugadores)
                .ThenInclude(pj => pj.Usuario)
                .Include(p => p.NodosPartida)
                .ThenInclude(np => np.Tropas)
                .Include(p => p.NodosPartida)
                .ThenInclude(np => np.Nodo)
                .Include(p => p.Mapa)
                .FirstOrDefaultAsync(p => p.Id == partidaId);
        }

        public async Task<Partida?> BuscarPartidaDisponibleAsync(int usuarioId)
        {
            return await _context.Partidas
                .Where(p => p.Estado == EstadoPartida.Esperando && 
                           p.Jugadores.Count == 1 && 
                           !p.Jugadores.Any(j => j.UsuarioId == usuarioId))
                .Include(p => p.Jugadores)
                .FirstOrDefaultAsync();
        }

        public async Task<Partida?> UnirseOCrearPartidaAsync(int usuarioId, int mapaId)
        {
            // Buscar partida disponible
            var partidaDisponible = await BuscarPartidaDisponibleAsync(usuarioId);
            
            if (partidaDisponible != null)
            {
                // Unirse a partida existente
                await UnirsePartidaAsync(partidaDisponible.Id, usuarioId);
                
                // Si ahora hay 2 jugadores, iniciar automáticamente
                if (partidaDisponible.Jugadores.Count + 1 == 2)
                {
                    await IniciarPartidaAsync(partidaDisponible.Id);
                }
                
                return partidaDisponible;
            }
            else
            {
                // Crear nueva partida
                return await CrearPartidaAsync(usuarioId, mapaId);
            }
        }
    }
}