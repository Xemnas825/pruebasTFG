using GameAPI.Models;

namespace GameAPI.Services
{
    public interface IMovimientoTropaService
    {
        Task<List<MovimientoTropa>> ObtenerMovimientosPartidaAsync(int partidaId);
        Task<MovimientoTropa?> ObtenerMovimientoAsync(int id);
        Task<bool> ProcesarMovimientoAsync(int movimientoId);
        Task<List<MovimientoTropa>> ObtenerMovimientosActivosAsync();
    }
}