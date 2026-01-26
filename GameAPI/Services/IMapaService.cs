using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IMapaService
    {
        Task<List<Mapa>> ObtenerMapasAsync();
        Task<Mapa?> ObtenerMapaAsync(int id);
        Task<List<Nodo>> ObtenerNodosMapaAsync(int mapaId);
    }
}