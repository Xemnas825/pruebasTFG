using GameAPI.Models;
using GameAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace GameAPI.Services
{
    public interface IMatchmakingService
    {
        Task<Partida?> BuscarOponente(int usuarioId, int mapaId);
        Task<bool> CancelarBusqueda(int usuarioId);
        Task<List<Usuario>> ObtenerJugadoresEnBusqueda();
    }

    public class MatchmakingService : IMatchmakingService
    {
        private readonly GameDbContext _context;
        private readonly IPartidaService _partidaService;

        public MatchmakingService(GameDbContext context, IPartidaService partidaService)
        {
            _context = context;
            _partidaService = partidaService;
        }

        public async Task<Partida?> BuscarOponente(int usuarioId, int mapaId)
        {
            // Verificar si el usuario ya está en una partida
            var partidaExistente = await _context.PartidaJugadores
                .Where(pj => pj.UsuarioId == usuarioId && pj.Partida.Estado == EstadoPartida.Esperando)
                .Include(pj => pj.Partida)
                .ThenInclude(p => p.Jugadores)
                .ThenInclude(pj => pj.Usuario)
                .Select(pj => pj.Partida)
                .FirstOrDefaultAsync();

            if (partidaExistente != null)
            {
                return partidaExistente;
            }

            // Buscar partida con jugador esperando
            var partidaDisponible = await _context.Partidas
                .Where(p => p.Estado == EstadoPartida.Esperando && p.MapaId == mapaId)
                .Include(p => p.Jugadores)
                .ThenInclude(pj => pj.Usuario)
                .ToListAsync();

            var partidaConUnJugador = partidaDisponible
                .Where(p => p.Jugadores.Count == 1 && !p.Jugadores.Any(j => j.UsuarioId == usuarioId))
                .FirstOrDefault();

            if (partidaConUnJugador != null)
            {
                // Unirse a partida existente
                var unido = await _partidaService.UnirsePartidaAsync(partidaConUnJugador.Id, usuarioId);
                
                if (unido)
                {
                    // Iniciar partida automáticamente
                    await _partidaService.IniciarPartidaAsync(partidaConUnJugador.Id);
                }
                
                // Devolver partida actualizada
                return await _partidaService.ObtenerPartidaAsync(partidaConUnJugador.Id);
            }
            else
            {
                // Crear nueva partida y esperar oponente
                return await _partidaService.CrearPartidaAsync(usuarioId, mapaId);
            }
        }

        public async Task<bool> CancelarBusqueda(int usuarioId)
        {
            var partida = await _context.Partidas
                .Where(p => p.Estado == EstadoPartida.Esperando && 
                           p.Jugadores.Count == 1 && 
                           p.Jugadores.Any(j => j.UsuarioId == usuarioId))
                .FirstOrDefaultAsync();

            if (partida != null)
            {
                _context.Partidas.Remove(partida);
                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<List<Usuario>> ObtenerJugadoresEnBusqueda()
        {
            return await _context.PartidaJugadores
                .Where(pj => pj.Partida.Estado == EstadoPartida.Esperando && 
                            pj.Partida.Jugadores.Count == 1)
                .Select(pj => pj.Usuario)
                .ToListAsync();
        }
    }
}