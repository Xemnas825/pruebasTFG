using GameAPI.Models;

namespace GameAPI.Services
{
    public interface ITropaService
    {
        Task<bool> CrearTropasAsync(int partidaId, int usuarioId, int nodoId, TipoTropa tipoTropa, int cantidad);
        Task<bool> EnviarTropasAsync(int partidaId, int usuarioId, int nodoOrigenId, int nodoDestinoId, TipoTropa tipoTropa, int cantidad);
        Task<List<Tropa>> ObtenerTropasPorNodoAsync(int nodoPartidaId);
        Task<bool> MoverTropasAsync(int movimientoId);
    }
}