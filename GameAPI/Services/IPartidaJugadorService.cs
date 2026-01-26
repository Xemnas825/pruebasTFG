using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IPartidaJugadorService
    {
        Task<List<PartidaJugador>> ObtenerJugadoresPartidaAsync(int partidaId);
        Task<PartidaJugador?> ObtenerPartidaJugadorAsync(int id);
        Task<bool> ActualizarBitcoinsAsync(int id, int bitcoins);
        Task<bool> ActualizarEstadoAsync(int id, EstadoJugador estado);
    }
}