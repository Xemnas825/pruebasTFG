using GameAPI.Models;

namespace GameAPI.Services
{
    public interface INodoPartidaService
    {
        Task<List<NodoPartida>> ObtenerNodosPartidaAsync(int partidaId);
        Task<NodoPartida?> ObtenerNodoPartidaAsync(int id);
        Task<bool> CambiarControladorAsync(int id, int? controladorId);
        Task<bool> ConquistarNodoAsync(int nodoPartidaId, int conquistadorId);
    }
}