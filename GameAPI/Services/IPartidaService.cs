using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IPartidaService
    {
        Task<Partida> CrearPartidaAsync(int usuarioId, int mapaId);
        Task<bool> UnirsePartidaAsync(int partidaId, int usuarioId);
        Task<bool> IniciarPartidaAsync(int partidaId);
        Task<Partida?> ObtenerPartidaAsync(int partidaId);
        Task<List<Partida>> ObtenerPartidasDisponiblesAsync();
        Task<bool> FinalizarPartidaAsync(int partidaId, int ganadorId);
        Task<Partida?> ObtenerPartidaCompletaAsync(int partidaId);
        Task<Partida?> BuscarPartidaDisponibleAsync(int usuarioId);
        Task<Partida?> UnirseOCrearPartidaAsync(int usuarioId, int mapaId);
    }
}