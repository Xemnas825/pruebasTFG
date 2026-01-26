using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IGameService
    {
        Task<Partida> CrearPartidaAsync(int usuarioId, int mapaId);
        Task<bool> UnirsePartidaAsync(int partidaId, int usuarioId);
        Task<bool> IniciarPartidaAsync(int partidaId);
        Task<bool> EnviarTropasAsync(int partidaId, int usuarioId, int nodoOrigenId, int nodoDestinoId, TipoTropa tipoTropa, int cantidad);
        Task<bool> CrearTropasAsync(int partidaId, int usuarioId, int nodoId, TipoTropa tipoTropa, int cantidad);
        Task<Partida?> ObtenerPartidaAsync(int partidaId);
        Task<List<Partida>> ObtenerPartidasDisponiblesAsync();
    }
}