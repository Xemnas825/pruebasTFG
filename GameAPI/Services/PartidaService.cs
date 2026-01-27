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
                
            if (partida == null || partida.Estado != EstadoPartida.Esperando)
                return false;

            if (partida.Jugadores.Count != 2)
                return false;

            // Crear NodoPartida para cada nodo del mapa
            var nodosBase = partida.Mapa.Nodos.Where(n => n.Tipo == TipoNodo.Base).ToList();
            var nodosNormales = partida.Mapa.Nodos.Where(n => n.Tipo != TipoNodo.Base).ToList();
            
            var nodosPartidaCreados = new List<NodoPartida>();
            
            // Asignar nodos base a los jugadores
            if (nodosBase.Count >= 2)
            {
                for (int i = 0; i < partida.Jugadores.Count && i < nodosBase.Count; i++)
                {
                    var jugador = partida.Jugadores.ElementAt(i);
                    var nodoBase = nodosBase[i];
                    
                    var nodoPartida = new NodoPartida
                    {
                        PartidaId = partidaId,
                        NodoId = nodoBase.Id,
                        ControladorId = jugador.Id,
                        FechaConquista = DateTime.UtcNow
                    };
                    
                    _context.NodoPartidas.Add(nodoPartida);
                    nodosPartidaCreados.Add(nodoPartida);
                }
            }
            
            // Crear NodoPartida para nodos neutrales
            foreach (var nodo in nodosNormales)
            {
                var nodoPartida = new NodoPartida
                {
                    PartidaId = partidaId,
                    NodoId = nodo.Id,
                    ControladorId = null // Neutral
                };
                
                _context.NodoPartidas.Add(nodoPartida);
            }

            // Cambiar estado a EnCurso
            partida.Estado = EstadoPartida.EnCurso;
            
            // Guardar cambios para obtener los IDs
            await _context.SaveChangesAsync();
            
            // Ahora actualizar los nodos base de los jugadores
            if (nodosPartidaCreados.Count >= 2)
            {
                for (int i = 0; i < partida.Jugadores.Count && i < nodosPartidaCreados.Count; i++)
                {
                    var jugador = partida.Jugadores.ElementAt(i);
                    jugador.NodoBaseId = nodosPartidaCreados[i].Id;
                }
                
                await _context.SaveChangesAsync();
            }
            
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