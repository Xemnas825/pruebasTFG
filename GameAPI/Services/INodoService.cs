using GameAPI.Models;

namespace GameAPI.Services
{
    public interface INodoService
    {
        Task<List<NodoPartida>> ObtenerNodosPartidaAsync(int partidaId);
        Task<Nodo?> ObtenerNodoAsync(int id);
        Task<NodoPartida?> ObtenerNodoPartidaAsync(int partidaId, int nodoId);
    }
}